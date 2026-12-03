
using MySqlConnector;
using Papelaria.Model;

namespace Papelaria.DAO;

public class MovimentacaoEstoqueDAO
{
    private readonly string _connectionString;

    public MovimentacaoEstoqueDAO(string connectionString)
    {
        _connectionString = connectionString;
    }

    // REGISTRAR MOVIMENTAÇÃO E ATUALIZAR ESTOQUE
    public void Registrar(MovimentacaoEstoque mov)
    {
        if (mov.ProdutoId <= 0)
            throw new Exception("Produto inválido.");

        if (mov.UsuarioId <= 0)
            throw new Exception(
                "Não foi possível identificar o usuário logado. Faça login novamente.");

        if (mov.Quantidade <= 0)
            throw new Exception("A quantidade deve ser maior que zero.");

        if (string.IsNullOrWhiteSpace(mov.Motivo))
            throw new Exception("Selecione o motivo da movimentação.");

        bool entrada = mov.Tipo == "Entrada";

        if (!entrada && mov.Tipo != "Saída")
            throw new Exception("Tipo de movimentação inválido.");

        string sqlConsultar = @"
            SELECT quantidade_atual
            FROM Estoque
            WHERE id_produto = @produto
            FOR UPDATE";

        string sqlAtualizar = entrada
            ? @"
                UPDATE Estoque
                SET quantidade_atual = quantidade_atual + @quantidade
                WHERE id_produto = @produto"
            : @"
                UPDATE Estoque
                SET quantidade_atual = quantidade_atual - @quantidade
                WHERE id_produto = @produto
                  AND quantidade_atual >= @quantidade";

        string sqlInserir = @"
            INSERT INTO MovimentacoesEstoque
            (
                id_produto,
                id_usuario,
                id_pedido,
                tipo,
                quantidade,
                motivo,
                observacao,
                estoque_apos,
                data_movimentacao
            )
            VALUES
            (
                @produto,
                @usuario,
                NULL,
                @tipo,
                @quantidade,
                @motivo,
                @observacao,
                @estoqueApos,
                @data
            )";

        using var conexao = new MySqlConnection(_connectionString);
        conexao.Open();

        using var transacao = conexao.BeginTransaction();

        try
        {
            int estoqueAtual;

            // 1. CONSULTAR E BLOQUEAR O ESTOQUE DO PRODUTO
            using (var comando = new MySqlCommand(
                sqlConsultar, conexao, transacao))
            {
                comando.Parameters.Add("@produto", MySqlDbType.Int32)
                    .Value = mov.ProdutoId;

                object? resultado = comando.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                    throw new Exception(
                        "Produto não encontrado no estoque.");

                estoqueAtual = Convert.ToInt32(resultado);
            }

            // 2. VALIDAR SAÍDA
            if (!entrada && mov.Quantidade > estoqueAtual)
            {
                throw new Exception(
                    $"Estoque insuficiente. Disponível: {estoqueAtual} unidade(s).");
            }

            // 3. ATUALIZAR O SALDO
            using (var comando = new MySqlCommand(
                sqlAtualizar, conexao, transacao))
            {
                comando.Parameters.Add("@quantidade", MySqlDbType.Int32)
                    .Value = mov.Quantidade;

                comando.Parameters.Add("@produto", MySqlDbType.Int32)
                    .Value = mov.ProdutoId;

                if (comando.ExecuteNonQuery() != 1)
                    throw new Exception(
                        "Não foi possível atualizar o estoque.");
            }

            // 4. CONSULTAR O SALDO APÓS A MOVIMENTAÇÃO
            using (var comando = new MySqlCommand(
                sqlConsultar.Replace(" FOR UPDATE", ""),
                conexao, transacao))
            {
                comando.Parameters.Add("@produto", MySqlDbType.Int32)
                    .Value = mov.ProdutoId;

                mov.EstoqueApos = Convert.ToInt32(
                    comando.ExecuteScalar());
            }

            // 5. GRAVAR O HISTÓRICO
            using (var comando = new MySqlCommand(
                sqlInserir, conexao, transacao))
            {
                comando.Parameters.Add("@produto", MySqlDbType.Int32)
                    .Value = mov.ProdutoId;

                comando.Parameters.Add("@usuario", MySqlDbType.Int32)
                    .Value = mov.UsuarioId;

                comando.Parameters.Add("@tipo", MySqlDbType.VarChar)
                    .Value = entrada ? "ENTRADA" : "SAIDA";

                comando.Parameters.Add("@quantidade", MySqlDbType.Int32)
                    .Value = mov.Quantidade;

                comando.Parameters.Add("@motivo", MySqlDbType.VarChar)
                    .Value = mov.Motivo;

                comando.Parameters.Add("@observacao", MySqlDbType.VarChar)
                    .Value = string.IsNullOrWhiteSpace(mov.Observacao)
                        ? DBNull.Value
                        : mov.Observacao.Trim();

                comando.Parameters.Add("@estoqueApos", MySqlDbType.Int32)
                    .Value = mov.EstoqueApos;

                comando.Parameters.Add("@data", MySqlDbType.DateTime)
                    .Value = mov.Data;

                comando.ExecuteNonQuery();
            }

            transacao.Commit();
        }
        catch
        {
            try
            {
                transacao.Rollback();
            }
            catch
            {
                // Mantém a exceção original.
            }

            throw;
        }
    }

    // LISTAR HISTÓRICO DE MOVIMENTAÇÕES
    public List<MovimentacaoEstoque> Listar(
        int produtoId,
        string tipo)
    {
        List<MovimentacaoEstoque> movimentacoes = new();

        string tipoBanco = tipo == "Entrada" ? "ENTRADA" : "SAIDA";

        string sql = @"
            SELECT
                m.id_movimentacao,
                m.id_produto,
                p.nome AS produto_nome,
                m.id_usuario,
                u.nome AS usuario_nome,
                m.tipo,
                m.quantidade,
                m.motivo,
                m.observacao,
                m.estoque_apos,
                m.data_movimentacao
            FROM MovimentacoesEstoque m
            INNER JOIN Produtos p
                ON p.id_produto = m.id_produto
            INNER JOIN Usuarios u
                ON u.id_usuario = m.id_usuario
            WHERE m.tipo = @tipo
              AND (@produto = 0 OR m.id_produto = @produto)
            ORDER BY m.data_movimentacao DESC,
                     m.id_movimentacao DESC";

        using var conexao = new MySqlConnection(_connectionString);
        using var comando = new MySqlCommand(sql, conexao);

        comando.Parameters.Add("@tipo", MySqlDbType.VarChar)
            .Value = tipoBanco;

        comando.Parameters.Add("@produto", MySqlDbType.Int32)
            .Value = produtoId;

        conexao.Open();

        using MySqlDataReader reader = comando.ExecuteReader();

        while (reader.Read())
        {
            movimentacoes.Add(new MovimentacaoEstoque
            {
                Id = reader.GetInt32("id_movimentacao"),
                ProdutoId = reader.GetInt32("id_produto"),
                ProdutoNome = reader.GetString("produto_nome"),
                UsuarioId = reader.GetInt32("id_usuario"),
                UsuarioNome = reader.GetString("usuario_nome"),
                Tipo = reader.GetString("tipo") == "ENTRADA"
                    ? "Entrada"
                    : "Saída",
                Quantidade = reader.GetInt32("quantidade"),
                Motivo = reader.IsDBNull(
                    reader.GetOrdinal("motivo"))
                    ? ""
                    : reader.GetString("motivo"),
                Observacao = reader.IsDBNull(
                    reader.GetOrdinal("observacao"))
                    ? ""
                    : reader.GetString("observacao"),
                EstoqueApos = reader.GetInt32("estoque_apos"),
                Data = reader.GetDateTime("data_movimentacao")
            });
        }

        return movimentacoes;
    }
}
