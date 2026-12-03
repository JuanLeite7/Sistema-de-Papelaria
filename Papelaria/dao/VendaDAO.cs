using MySqlConnector;
using Papelaria.Model;
using static Papelaria.Model.VendaResumo;

namespace Papelaria.DAO
{
    public class VendaDAO
    {
        private readonly string _connectionString;

        public VendaDAO(string connectionString)
        {
            _connectionString = connectionString;
        }

        // CONVERTER FORMA DE PAGAMENTO PARA O BANCO
        private string? ConverterPagamento(string? pagamento)
        {
            if (string.IsNullOrWhiteSpace(pagamento))
                return null;

            return pagamento.Trim().ToUpperInvariant() switch
            {
                "DINHEIRO" => "DINHEIRO",
                "PIX" => "PIX",
                "CARTÃO DE CRÉDITO" or "CARTAO DE CREDITO"
                    => "CARTAO_CREDITO",
                "CARTÃO DE DÉBITO" or "CARTAO DE DEBITO"
                    => "CARTAO_DEBITO",
                _ => throw new Exception("Forma de pagamento inválida.")
            };
        }

        // CONVERTER FORMA DE PAGAMENTO PARA A TELA
        private string ConverterPagamentoParaTela(string? pagamento)
        {
            if (string.IsNullOrWhiteSpace(pagamento))
                return "";

            return pagamento switch
            {
                "DINHEIRO" => "Dinheiro",
                "PIX" => "Pix",
                "CARTAO_CREDITO" => "Cartão de crédito",
                "CARTAO_DEBITO" => "Cartão de débito",
                _ => pagamento
            };
        }


        // VALIDAR QUANTIDADE DE PARCELAS
        private void ValidarParcelamento(Venda venda)
        {
            if (string.Equals(venda.FormaPagamento, "Cartão de crédito",
                StringComparison.OrdinalIgnoreCase))
            {
                if (venda.QuantidadeParcelas < 1 || venda.QuantidadeParcelas > 10)
                    throw new Exception("O cartão de crédito permite parcelamento de 1x até 10x.");
            }
            else
            {
                venda.QuantidadeParcelas = 1;
            }
        }

        private void Exec(
            MySqlConnection conexao,
            MySqlTransaction transacao,
            string sql,
            params (string Nome, MySqlDbType Tipo, object? Valor)[] parametros)
        {
            using (MySqlCommand comando = new MySqlCommand(
                sql, conexao, transacao))
            {
                foreach (var p in parametros)
                {
                    comando.Parameters.Add(p.Nome, p.Tipo).Value =
                        p.Valor ?? DBNull.Value;
                }

                comando.ExecuteNonQuery();
            }
        }

        // REGISTRAR VENDA COM TRANSAÇÃO

        public void Registrar(Venda venda, int usuarioId)
        {
            if (venda.Itens == null || venda.Itens.Count == 0)
                throw new Exception("A venda precisa possuir pelo menos um item.");

            if (venda.Itens.Any(i => i.Quantidade <= 0 ||
                i.PrecoUnitario < 0))
                throw new Exception("Existem itens com valores inválidos.");

            if (venda.Itens.GroupBy(i => i.ProdutoId)
                .Any(g => g.Count() > 1))
                throw new Exception("Existem produtos duplicados.");

            decimal subtotalCalculado = venda.Itens.Sum(i => i.Subtotal);

            if (venda.Desconto < 0 ||
                venda.Desconto > subtotalCalculado)
                throw new Exception("Desconto inválido.");

            venda.Subtotal = subtotalCalculado;
            venda.Total = venda.Subtotal - venda.Desconto;
            ValidarParcelamento(venda);

            string sqlVenda = @"
        INSERT INTO Vendas
        (id_cliente, id_usuario, data_venda,
         valor_total, forma_pagamento, quantidade_parcelas, status)
        VALUES
        (@cliente, @usuario, @data,
         @total, @pagamento, @parcelas, 'CONCLUIDA')";

            string sqlVerificarEstoque = @"
        SELECT quantidade_atual
        FROM Estoque
        WHERE id_produto = @produto
        FOR UPDATE";

            string sqlItem = @"
        INSERT INTO ItensVenda
        (id_venda, id_produto, quantidade,
         preco_unitario, desconto)
        VALUES
        (@venda, @produto, @quantidade,
         @preco, @desconto)";

            string sqlBaixarEstoque = @"
        UPDATE Estoque
        SET quantidade_atual = quantidade_atual - @quantidade
        WHERE id_produto = @produto
        AND quantidade_atual >= @quantidade";

            using (MySqlConnection conexao =
                new MySqlConnection(_connectionString))
            {
                MySqlTransaction? transacao = null;

                try
                {
                    conexao.Open();
                    transacao = conexao.BeginTransaction();

                    // 1. VERIFICAR ESTOQUE
                    foreach (var item in venda.Itens)
                    {
                        using (MySqlCommand verificar = new MySqlCommand(
                            sqlVerificarEstoque, conexao, transacao))
                        {
                            verificar.Parameters.Add("@produto",
                                MySqlDbType.Int32).Value = item.ProdutoId;

                            object resultado = verificar.ExecuteScalar();

                            if (resultado == null ||
                                resultado == DBNull.Value)
                                throw new Exception(
                                    $"Produto {item.ProdutoNome} não possui registro de estoque.");

                            int disponivel = Convert.ToInt32(resultado);

                            if (disponivel < item.Quantidade)
                                throw new Exception(
                                    $"Estoque insuficiente para {item.ProdutoNome}.");
                        }
                    }

                    // 2. INSERIR VENDA
                    using (MySqlCommand comando = new MySqlCommand(
                        sqlVenda, conexao, transacao))
                    {
                        comando.Parameters.Add("@cliente", MySqlDbType.Int32)
                            .Value = venda.ClienteId.HasValue
                                ? venda.ClienteId.Value : DBNull.Value;

                        comando.Parameters.Add("@usuario", MySqlDbType.Int32)
                            .Value = usuarioId;

                        comando.Parameters.Add("@data", MySqlDbType.DateTime)
                            .Value = venda.Data;

                        comando.Parameters.Add("@total", MySqlDbType.Decimal)
                            .Value = venda.Total;

                        comando.Parameters.Add("@pagamento", MySqlDbType.VarChar)
                            .Value = (object?)ConverterPagamento(venda.FormaPagamento)
                            ?? DBNull.Value;

                        comando.Parameters.Add("@parcelas", MySqlDbType.Int32)
                            .Value = venda.QuantidadeParcelas;

                        comando.ExecuteNonQuery();

                        venda.Id = Convert.ToInt32(comando.LastInsertedId);
                    }

                    // 3. DISTRIBUIR DESCONTO ENTRE OS ITENS
                    decimal descontoAcumulado = 0m;

                    for (int i = 0; i < venda.Itens.Count; i++)
                    {
                        var item = venda.Itens[i];

                        decimal descontoItem;

                        if (venda.Subtotal == 0)
                        {
                            descontoItem = 0m;
                        }
                        else if (i == venda.Itens.Count - 1)
                        {
                            descontoItem =
                                venda.Desconto - descontoAcumulado;
                        }
                        else
                        {
                            descontoItem = Math.Round(
                                venda.Desconto * item.Subtotal / venda.Subtotal,
                                2,
                                MidpointRounding.AwayFromZero);

                            descontoAcumulado += descontoItem;
                        }

                        // 4. INSERIR ITEM
                        using (MySqlCommand comandoItem = new MySqlCommand(
                            sqlItem, conexao, transacao))
                        {
                            comandoItem.Parameters.Add("@venda",
                                MySqlDbType.Int32).Value = venda.Id;

                            comandoItem.Parameters.Add("@produto",
                                MySqlDbType.Int32).Value = item.ProdutoId;

                            comandoItem.Parameters.Add("@quantidade",
                                MySqlDbType.Int32).Value = item.Quantidade;

                            comandoItem.Parameters.Add("@preco",
                                MySqlDbType.Decimal).Value = item.PrecoUnitario;

                            comandoItem.Parameters.Add("@desconto",
                                MySqlDbType.Decimal).Value = descontoItem;

                            comandoItem.ExecuteNonQuery();
                        }

                        // 5. BAIXAR ESTOQUE
                        using (MySqlCommand estoque = new MySqlCommand(
                            sqlBaixarEstoque, conexao, transacao))
                        {
                            estoque.Parameters.Add("@quantidade",
                                MySqlDbType.Int32).Value = item.Quantidade;

                            estoque.Parameters.Add("@produto",
                                MySqlDbType.Int32).Value = item.ProdutoId;

                            if (estoque.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    $"Não foi possível atualizar o estoque de {item.ProdutoNome}.");
                        }

                        // 6. REGISTRAR SAÍDA NO HISTÓRICO
                        string sqlMovimentacao = @"
                            INSERT INTO MovimentacoesEstoque
                            (id_produto, id_usuario, id_pedido,
                             tipo, quantidade, motivo)
                            VALUES
                            (@produto, @usuario, NULL,
                             'SAIDA', @quantidade, 'Venda realizada');";

                        using (MySqlCommand movimentacao = new MySqlCommand(
                            sqlMovimentacao, conexao, transacao))
                        {
                            movimentacao.Parameters.Add("@produto", MySqlDbType.Int32)
                                .Value = item.ProdutoId;

                            movimentacao.Parameters.Add("@usuario", MySqlDbType.Int32)
                                .Value = usuarioId;

                            movimentacao.Parameters.Add("@quantidade", MySqlDbType.Int32)
                                .Value = item.Quantidade;

                            movimentacao.ExecuteNonQuery();
                        }
                    }

                    // 7. CONFIRMAR
                    transacao.Commit();

                    venda.Status = "CONCLUIDA";
                }
                catch (Exception ex)
                {
                    try
                    {
                        transacao?.Rollback();
                    }
                    catch (MySqlException)
                    {
                        // Preserva a exceção original.
                    }

                    throw new Exception(
                        "Erro ao registrar venda: " + ex.Message, ex);
                }
                finally
                {
                    transacao?.Dispose();
                }
            }
        }


        public int SalvarPendente(Venda venda, int usuarioId)
        {
            if (venda.Itens == null || venda.Itens.Count == 0)
                throw new Exception("A venda precisa possuir pelo menos um item.");

            if (venda.Itens.Any(i => i.Quantidade <= 0 ||
                i.PrecoUnitario < 0))
                throw new Exception("Existem itens com valores inválidos.");

            if (venda.Itens.GroupBy(i => i.ProdutoId)
                .Any(g => g.Count() > 1))
                throw new Exception("Existem produtos duplicados.");

            decimal subtotal = venda.Itens.Sum(i => i.Subtotal);

            if (venda.Desconto < 0 || venda.Desconto > subtotal)
                throw new Exception("Desconto inválido.");

            venda.Subtotal = subtotal;
            venda.Total = subtotal - venda.Desconto;
            ValidarParcelamento(venda);

            string? pagamento = ConverterPagamento(venda.FormaPagamento);

            using (MySqlConnection conexao =
                new MySqlConnection(_connectionString))
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        if (venda.Id == 0)
                        {
                            string sql = @"
                        INSERT INTO Vendas
                        (id_cliente, id_usuario, data_venda,
                         valor_total, forma_pagamento, quantidade_parcelas, status)
                        VALUES
                        (@cliente, @usuario, @data,
                         @total, @pagamento, @parcelas, 'PENDENTE')";

                            using (MySqlCommand comando = new MySqlCommand(
                                sql, conexao, transacao))
                            {
                                comando.Parameters.Add("@cliente", MySqlDbType.Int32)
                                    .Value = venda.ClienteId.HasValue
                                        ? venda.ClienteId.Value : DBNull.Value;

                                comando.Parameters.Add("@usuario", MySqlDbType.Int32)
                                    .Value = usuarioId;

                                comando.Parameters.Add("@data", MySqlDbType.DateTime)
                                    .Value = venda.Data;

                                comando.Parameters.Add("@total", MySqlDbType.Decimal)
                                    .Value = venda.Total;

                                comando.Parameters.Add("@pagamento", MySqlDbType.VarChar)
                                    .Value = (object?)pagamento ?? DBNull.Value;

                                comando.Parameters.Add("@parcelas", MySqlDbType.Int32)
                                    .Value = venda.QuantidadeParcelas;

                                comando.ExecuteNonQuery();

                                venda.Id = Convert.ToInt32(comando.LastInsertedId);
                            }
                        }
                        else
                        {
                            string sql = @"
                        UPDATE Vendas
                        SET id_cliente = @cliente,
                            id_usuario = @usuario,
                            data_venda = @data,
                            valor_total = @total,
                            forma_pagamento = @pagamento,
                            quantidade_parcelas = @parcelas
                        WHERE id_venda = @id
                        AND status = 'PENDENTE'";

                            using (MySqlCommand comando = new MySqlCommand(
                                sql, conexao, transacao))
                            {
                                comando.Parameters.Add("@cliente", MySqlDbType.Int32)
                                    .Value = venda.ClienteId.HasValue
                                        ? venda.ClienteId.Value : DBNull.Value;

                                comando.Parameters.Add("@usuario", MySqlDbType.Int32)
                                    .Value = usuarioId;

                                comando.Parameters.Add("@data", MySqlDbType.DateTime)
                                    .Value = venda.Data;

                                comando.Parameters.Add("@total", MySqlDbType.Decimal)
                                    .Value = venda.Total;

                                comando.Parameters.Add("@pagamento", MySqlDbType.VarChar)
                                    .Value = (object?)pagamento ?? DBNull.Value;

                                comando.Parameters.Add("@parcelas", MySqlDbType.Int32)
                                    .Value = venda.QuantidadeParcelas;

                                comando.Parameters.Add("@id", MySqlDbType.Int32)
                                    .Value = venda.Id;

                                if (comando.ExecuteNonQuery() != 1)
                                    throw new Exception(
                                        "Venda não encontrada ou não está pendente.");
                            }

                            Exec(conexao, transacao,
                                @"DELETE FROM ItensVenda
                          WHERE id_venda = @id",
                                ("@id", MySqlDbType.Int32, venda.Id));
                        }

                        // Distribuir desconto entre os itens
                        decimal descontoAcumulado = 0m;

                        for (int i = 0; i < venda.Itens.Count; i++)
                        {
                            var item = venda.Itens[i];

                            decimal descontoItem;

                            if (subtotal == 0)
                            {
                                descontoItem = 0m;
                            }
                            else if (i == venda.Itens.Count - 1)
                            {
                                descontoItem = venda.Desconto - descontoAcumulado;
                            }
                            else
                            {
                                descontoItem = Math.Round(
                                    venda.Desconto * item.Subtotal / subtotal,
                                    2,
                                    MidpointRounding.AwayFromZero);

                                descontoAcumulado += descontoItem;
                            }

                            Exec(conexao, transacao,
                                @"INSERT INTO ItensVenda
                          (id_venda, id_produto, quantidade,
                           preco_unitario, desconto)
                          VALUES
                          (@venda, @produto, @quantidade,
                           @preco, @desconto)",
                                ("@venda", MySqlDbType.Int32, venda.Id),
                                ("@produto", MySqlDbType.Int32, item.ProdutoId),
                                ("@quantidade", MySqlDbType.Int32, item.Quantidade),
                                ("@preco", MySqlDbType.Decimal, item.PrecoUnitario),
                                ("@desconto", MySqlDbType.Decimal, descontoItem));
                        }

                        transacao.Commit();

                        venda.Status = "PENDENTE";

                        return venda.Id;
                    }
                    catch
                    {
                        try
                        {
                            transacao.Rollback();
                        }
                        catch (MySqlException)
                        {
                            // Preserva a exceção original.
                        }

                        throw;
                    }
                }
            }
        }



        public Venda? Carregar(int id)
        {
            Venda? venda = null;

            string sqlVenda = @"
        SELECT
            v.id_venda,
            v.id_cliente,
            v.data_venda,
            v.valor_total,
            v.forma_pagamento,
            v.quantidade_parcelas,
            v.status,
            COALESCE(SUM(i.desconto), 0) AS desconto_total
        FROM Vendas v
        LEFT JOIN ItensVenda i
            ON i.id_venda = v.id_venda
        WHERE v.id_venda = @id
          AND v.status = 'PENDENTE'
        GROUP BY
            v.id_venda, v.id_cliente, v.data_venda,
            v.valor_total, v.forma_pagamento, v.quantidade_parcelas, v.status";

            using (MySqlConnection conexao =
                new MySqlConnection(_connectionString))
            {
                conexao.Open();

                using (MySqlCommand comando = new MySqlCommand(
                    sqlVenda, conexao))
                {
                    comando.Parameters.Add("@id", MySqlDbType.Int32)
                        .Value = id;

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            venda = new Venda
                            {
                                Id = reader.GetInt32("id_venda"),

                                ClienteId = reader.IsDBNull(
                                    reader.GetOrdinal("id_cliente"))
                                    ? null : reader.GetInt32("id_cliente"),

                                Data = reader.GetDateTime("data_venda"),

                                Total = reader.GetDecimal("valor_total"),

                                QuantidadeParcelas = reader.GetInt32("quantidade_parcelas"),

                                Desconto = reader.GetDecimal("desconto_total"),

                                FormaPagamento = reader.IsDBNull(
                                    reader.GetOrdinal("forma_pagamento"))
                                    ? ""
                                    : ConverterPagamentoParaTela(
                                    reader.GetString("forma_pagamento")),

                                Status = reader.GetString("status"),

                                Itens = new List<ItemVenda>()
                            };
                        }
                    }
                }

                if (venda == null)
                    return null;

                string sqlItens = @"
           SELECT
    i.id_produto,
    p.nome AS produto_nome,
    i.quantidade,
    i.preco_unitario,
    i.desconto
            FROM ItensVenda i
            INNER JOIN Produtos p
                ON p.id_produto = i.id_produto
            WHERE i.id_venda = @id
            ORDER BY i.id_item_venda";

                using (MySqlCommand comandoItens = new MySqlCommand(
                    sqlItens, conexao))
                {
                    comandoItens.Parameters.Add("@id", MySqlDbType.Int32)
                        .Value = id;

                    using (MySqlDataReader reader = comandoItens.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            venda.Itens.Add(new ItemVenda
                            {
                                ProdutoId = reader.GetInt32("id_produto"),
                                ProdutoNome = reader.GetString("produto_nome"),
                                Quantidade = reader.GetInt32("quantidade"),
                                PrecoUnitario = reader.GetDecimal("preco_unitario"),
                                Desconto = reader.GetDecimal("desconto")
                            });
                        }
                    }
                }
            }

            venda.Subtotal = venda.Itens.Sum(i => i.Subtotal);

            return venda;
        }


        public List<VendaResumo> Listar(FiltroListaVendas f)
        {
            List<VendaResumo> lista = new List<VendaResumo>();

            string sql = @"
        SELECT
            v.id_venda,
            v.data_venda,
            COALESCE(c.nome, 'Consumidor final') AS cliente_nome,
            v.forma_pagamento,
            v.valor_total,
            v.status
        FROM Vendas v
        LEFT JOIN Clientes c
            ON c.id_cliente = v.id_cliente
        WHERE v.data_venda >= @inicio
          AND v.data_venda < @fim";

            if (!string.IsNullOrWhiteSpace(f.Status))
                sql += " AND v.status = @status";

            if (!string.IsNullOrWhiteSpace(f.Pagamento))
                sql += " AND v.forma_pagamento = @pagamento";

            sql += " ORDER BY v.data_venda DESC";

            using (MySqlConnection conexao =
                new MySqlConnection(_connectionString))
            {
                conexao.Open();

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.Add("@inicio", MySqlDbType.DateTime)
                        .Value = f.De.Date;

                    comando.Parameters.Add("@fim", MySqlDbType.DateTime)
                        .Value = f.Ate.Date.AddDays(1);

                    if (!string.IsNullOrWhiteSpace(f.Status))
                    {
                        string status = f.Status.Trim().ToUpperInvariant();

                        if (status != "PENDENTE" &&
                            status != "CONCLUIDA" &&
                            status != "CANCELADA")
                            throw new Exception("Status de venda inválido.");

                        comando.Parameters.Add("@status", MySqlDbType.VarChar)
                            .Value = status;
                    }

                    if (!string.IsNullOrWhiteSpace(f.Pagamento))
                    {
                        comando.Parameters.Add("@pagamento", MySqlDbType.VarChar)
                            .Value = ConverterPagamento(f.Pagamento);
                    }

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new VendaResumo
                            {
                                Id = reader.GetInt32("id_venda"),

                                Data = reader.GetDateTime("data_venda"),

                                ClienteNome = reader.GetString("cliente_nome"),

                                FormaPagamento = reader.IsDBNull(
    reader.GetOrdinal("forma_pagamento"))
    ? ""
    : ConverterPagamentoParaTela(
        reader.GetString("forma_pagamento")),

                                Total = reader.GetDecimal("valor_total"),

                                Status = reader.GetString("status")
                            });
                        }
                    }
                }
            }

            return lista;
        }


        // LISTAR HISTÓRICO DE VENDAS (filtros opcionais por cliente e período)
        public List<Venda> Listar(string cliente = "", DateTime? inicio = null, DateTime? fim = null)
        {
            List<Venda> vendas = new List<Venda>();
            cliente = cliente?.Trim() ?? "";

            string sqlVendas = @"
        SELECT
            v.id_venda,
            v.id_cliente,
            COALESCE(c.nome, 'Consumidor final') AS cliente_nome,
            v.data_venda,
            v.valor_total,
            v.forma_pagamento,
            v.quantidade_parcelas,
            COALESCE((SELECT SUM(iv.desconto)
                      FROM ItensVenda iv
                      WHERE iv.id_venda = v.id_venda), 0) AS desconto_total
        FROM Vendas v
        LEFT JOIN Clientes c
            ON v.id_cliente = c.id_cliente
        WHERE v.status = 'CONCLUIDA'
          AND (@cliente = '' OR COALESCE(c.nome, 'Consumidor final') LIKE @like)
          AND (@inicio IS NULL OR v.data_venda >= @inicio)
          AND (@fim IS NULL OR v.data_venda < @fim)
        ORDER BY v.data_venda DESC";

            try
            {
                using (MySqlConnection conexao = new MySqlConnection(_connectionString))
                {
                    conexao.Open();

                    // 1. VENDAS
                    using (MySqlCommand comando = new MySqlCommand(sqlVendas, conexao))
                    {
                        comando.Parameters.Add("@cliente", MySqlDbType.VarChar).Value = cliente;
                        comando.Parameters.Add("@like", MySqlDbType.VarChar).Value = "%" + cliente + "%";
                        comando.Parameters.Add("@inicio", MySqlDbType.DateTime).Value =
                            inicio.HasValue ? inicio.Value.Date : DBNull.Value;
                        // fim inclusivo: até o último instante do dia
                        comando.Parameters.Add("@fim", MySqlDbType.DateTime).Value =
                            fim.HasValue ? fim.Value.Date.AddDays(1) : DBNull.Value;

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                vendas.Add(new Venda
                                {
                                    Id = reader.GetInt32("id_venda"),
                                    ClienteId = reader.IsDBNull(reader.GetOrdinal("id_cliente"))
                                        ? null : reader.GetInt32("id_cliente"),
                                    ClienteNome = reader.GetString("cliente_nome"),
                                    Data = reader.GetDateTime("data_venda"),
                                    Total = reader.GetDecimal("valor_total"),
                                    QuantidadeParcelas = reader.GetInt32("quantidade_parcelas"),
                                    Desconto = reader.GetDecimal("desconto_total"),
                                    FormaPagamento = reader.IsDBNull(
    reader.GetOrdinal("forma_pagamento"))
    ? ""
    : ConverterPagamentoParaTela(
        reader.GetString("forma_pagamento")),
                                    Itens = new List<ItemVenda>()
                                });
                            }
                        }
                    }

                    if (vendas.Count == 0)
                        return vendas;

                    // 2. ITENS DE TODAS AS VENDAS EM UMA ÚNICA CONSULTA
                    var porId = vendas.ToDictionary(v => v.Id);
                    string ids = string.Join(",", porId.Keys); // são só inteiros vindos do banco

                    string sqlItens = $@"
                SELECT
                    iv.id_venda,
                    iv.id_produto,
                    p.nome AS produto_nome,
                    iv.quantidade,
                    iv.preco_unitario
                FROM ItensVenda iv
                INNER JOIN Produtos p
                    ON iv.id_produto = p.id_produto
                WHERE iv.id_venda IN ({ids})
                ORDER BY iv.id_venda, iv.id_item_venda";

                    using (MySqlCommand comandoItens = new MySqlCommand(sqlItens, conexao))
                    using (MySqlDataReader reader = comandoItens.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            porId[reader.GetInt32("id_venda")].Itens.Add(new ItemVenda
                            {
                                ProdutoId = reader.GetInt32("id_produto"),
                                ProdutoNome = reader.GetString("produto_nome"),
                                Quantidade = reader.GetInt32("quantidade"),
                                PrecoUnitario = reader.GetDecimal("preco_unitario")
                            });
                        }
                    }
                }

                foreach (var venda in vendas)
                    venda.Subtotal = venda.Itens.Sum(i => i.Subtotal);

                return vendas;
            }
            catch (MySqlException ex)
            {
                throw new Exception("Erro ao listar vendas: " + ex.Message, ex);
            }
        }

        // OBTER VENDA PELO ID
        public Venda? ObterPorId(int id)
        {
            Venda? venda = Listar()
                .FirstOrDefault(v => v.Id == id);

            return venda;
        }

        // CANCELAR VENDA E DEVOLVER PRODUTOS AO ESTOQUE
        public void CancelarVenda(int vendaId)
        {
            string sqlVerificar = @"
                SELECT status, id_usuario
                FROM Vendas
                WHERE id_venda = @id
                FOR UPDATE";

            string sqlItens = @"
                SELECT id_produto, quantidade
                FROM ItensVenda
                WHERE id_venda = @id";

            string sqlEstoque = @"
                UPDATE Estoque
                SET quantidade_atual = quantidade_atual + @quantidade
                WHERE id_produto = @produto";

            string sqlCancelar = @"
                UPDATE Vendas
                SET status = 'CANCELADA'
                WHERE id_venda = @id
                AND status = 'CONCLUIDA'";

            using (MySqlConnection conexao =
                new MySqlConnection(_connectionString))
            {
                MySqlTransaction? transacao = null;

                try
                {
                    conexao.Open();
                    transacao = conexao.BeginTransaction();

                    // 1. VERIFICAR VENDA E IDENTIFICAR O USUÁRIO
                    int usuarioId;

                    using (MySqlCommand verificar = new MySqlCommand(
                        sqlVerificar, conexao, transacao))
                    {
                        verificar.Parameters.Add("@id", MySqlDbType.Int32)
                            .Value = vendaId;

                        using (MySqlDataReader reader = verificar.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new Exception("Venda não encontrada.");

                            if (reader["status"].ToString() != "CONCLUIDA")
                                throw new Exception(
                                    "Esta venda já está cancelada ou não foi concluída.");

                            usuarioId = Convert.ToInt32(reader["id_usuario"]);
                        }
                    }

                    // 2. BUSCAR ITENS DA VENDA
                    List<ItemVenda> itens = new List<ItemVenda>();

                    using (MySqlCommand comando = new MySqlCommand(
                        sqlItens, conexao, transacao))
                    {
                        comando.Parameters.Add("@id", MySqlDbType.Int32)
                            .Value = vendaId;

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                itens.Add(new ItemVenda
                                {
                                    ProdutoId = reader.GetInt32("id_produto"),
                                    Quantidade = reader.GetInt32("quantidade")
                                });
                            }
                        }
                    }

                    if (itens.Count == 0)
                        throw new Exception("A venda não possui itens para devolver.");

                    // 3. DEVOLVER QUANTIDADES E REGISTRAR ENTRADAS
                    foreach (var item in itens)
                    {
                        using (MySqlCommand estoque = new MySqlCommand(
                            sqlEstoque, conexao, transacao))
                        {
                            estoque.Parameters.Add("@quantidade", MySqlDbType.Int32)
                                .Value = item.Quantidade;

                            estoque.Parameters.Add("@produto", MySqlDbType.Int32)
                                .Value = item.ProdutoId;

                            if (estoque.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "Não foi possível devolver um produto ao estoque.");
                        }

                        string sqlMovimentacao = @"
                            INSERT INTO MovimentacoesEstoque
                            (id_produto, id_usuario, id_pedido,
                             tipo, quantidade, motivo)
                            VALUES
                            (@produto, @usuario, NULL,
                             'ENTRADA', @quantidade, 'Cancelamento de venda');";

                        using (MySqlCommand movimentacao = new MySqlCommand(
                            sqlMovimentacao, conexao, transacao))
                        {
                            movimentacao.Parameters.Add("@produto", MySqlDbType.Int32)
                                .Value = item.ProdutoId;

                            movimentacao.Parameters.Add("@usuario", MySqlDbType.Int32)
                                .Value = usuarioId;

                            movimentacao.Parameters.Add("@quantidade", MySqlDbType.Int32)
                                .Value = item.Quantidade;

                            movimentacao.ExecuteNonQuery();
                        }
                    }

                    // 4. ALTERAR STATUS DA VENDA
                    using (MySqlCommand cancelar = new MySqlCommand(
                        sqlCancelar, conexao, transacao))
                    {
                        cancelar.Parameters.Add("@id", MySqlDbType.Int32)
                            .Value = vendaId;

                        if (cancelar.ExecuteNonQuery() != 1)
                            throw new Exception(
                                "Não foi possível cancelar a venda.");
                    }

                    // 5. CONFIRMAR OPERAÇÕES
                    transacao.Commit();
                }
                catch (Exception ex)
                {
                    try
                    {
                        transacao?.Rollback();
                    }
                    catch (MySqlException)
                    {
                        // Preserva a exceção original.
                    }

                    throw new Exception(
                        "Erro ao cancelar venda: " + ex.Message, ex);
                }
                finally
                {
                    transacao?.Dispose();
                }
            }
        }


        public void ExcluirPendente(int id)
        {
            using (MySqlConnection conexao =
                new MySqlConnection(_connectionString))
            {
                conexao.Open();

                using (MySqlTransaction transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        string sqlVerificar = @"
                    SELECT status
                    FROM Vendas
                    WHERE id_venda = @id
                    FOR UPDATE";

                        using (MySqlCommand verificar = new MySqlCommand(
                            sqlVerificar, conexao, transacao))
                        {
                            verificar.Parameters.Add("@id", MySqlDbType.Int32)
                                .Value = id;

                            object? resultado = verificar.ExecuteScalar();

                            if (resultado == null)
                                throw new Exception("Venda não encontrada.");

                            if (Convert.ToString(resultado) != "PENDENTE")
                                throw new Exception(
                                    "Somente vendas pendentes podem ser excluídas.");
                        }

                        Exec(conexao, transacao,
                            @"DELETE FROM ItensVenda
                      WHERE id_venda = @id",
                            ("@id", MySqlDbType.Int32, id));

                        Exec(conexao, transacao,
                            @"DELETE FROM Vendas
                      WHERE id_venda = @id
                      AND status = 'PENDENTE'",
                            ("@id", MySqlDbType.Int32, id));

                        transacao.Commit();
                    }
                    catch
                    {
                        try
                        {
                            transacao.Rollback();
                        }
                        catch (MySqlException)
                        {
                            // Preserva a exceção original.
                        }

                        throw;
                    }
                }
            }
        }

    }
}