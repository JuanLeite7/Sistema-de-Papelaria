using MySqlConnector;
using Papelaria.Conexao;
using Papelaria.Model;

namespace Papelaria.DAO;

public class DashboardDAO
{
    public DashboardDados ObterDados()
    {
        var dados = new DashboardDados();

        using var conexao = ConexaoMySQL.ObterConexao();
        conexao.Open();

        dados.ProdutosAtivos = ConsultarInteiro(
            conexao,
            "SELECT COUNT(*) FROM Produtos WHERE status = TRUE;");

        dados.VendasHoje = ConsultarInteiro(
            conexao,
            @"SELECT COUNT(*)
              FROM Vendas
              WHERE status = 'CONCLUIDA'
                AND data_venda >= CURDATE()
                AND data_venda < CURDATE() + INTERVAL 1 DAY;");

        dados.FaturamentoHoje = ConsultarDecimal(
            conexao,
            @"SELECT COALESCE(SUM(valor_total), 0)
              FROM Vendas
              WHERE status = 'CONCLUIDA'
                AND data_venda >= CURDATE()
                AND data_venda < CURDATE() + INTERVAL 1 DAY;");

        dados.EstoqueBaixo = ConsultarInteiro(
            conexao,
            @"SELECT COUNT(*)
              FROM Estoque e
              INNER JOIN Produtos p ON p.id_produto = e.id_produto
              WHERE p.status = TRUE
                AND e.quantidade_atual <= e.quantidade_minima;");

        dados.ClientesCadastrados = ConsultarInteiro(
            conexao,
            "SELECT COUNT(*) FROM Clientes;");

        CarregarVendasUltimosSeteDias(conexao, dados);
        CarregarUltimasVendas(conexao, dados);

        return dados;
    }

    private static int ConsultarInteiro(MySqlConnection conexao, string sql)
    {
        using var comando = new MySqlCommand(sql, conexao);
        return Convert.ToInt32(comando.ExecuteScalar() ?? 0);
    }

    private static decimal ConsultarDecimal(MySqlConnection conexao, string sql)
    {
        using var comando = new MySqlCommand(sql, conexao);
        return Convert.ToDecimal(comando.ExecuteScalar() ?? 0m);
    }

    private static void CarregarVendasUltimosSeteDias(
        MySqlConnection conexao,
        DashboardDados dados)
    {
        var valores = new Dictionary<DateTime, decimal>();

        for (int i = 6; i >= 0; i--)
            valores[DateTime.Today.AddDays(-i)] = 0m;

        const string sql = @"
            SELECT DATE(data_venda) AS dia,
                   COALESCE(SUM(valor_total), 0) AS faturamento
            FROM Vendas
            WHERE status = 'CONCLUIDA'
              AND data_venda >= CURDATE() - INTERVAL 6 DAY
              AND data_venda < CURDATE() + INTERVAL 1 DAY
            GROUP BY DATE(data_venda)
            ORDER BY dia;";

        using var comando = new MySqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();

        while (leitor.Read())
        {
            DateTime dia = Convert.ToDateTime(leitor["dia"]).Date;
            decimal valor = Convert.ToDecimal(leitor["faturamento"]);

            if (valores.ContainsKey(dia))
                valores[dia] = valor;
        }

        dados.VendasUltimosSeteDias = valores
            .OrderBy(item => item.Key)
            .Select(item => new PontoGraficoDashboard
            {
                Data = item.Key,
                Faturamento = item.Value
            })
            .ToList();
    }

    private static void CarregarUltimasVendas(
        MySqlConnection conexao,
        DashboardDados dados)
    {
        const string sql = @"
            SELECT v.id_venda,
                   v.data_venda,
                   COALESCE(c.nome, 'Consumidor final') AS cliente,
                   v.forma_pagamento,
                   v.valor_total
            FROM Vendas v
            LEFT JOIN Clientes c ON c.id_cliente = v.id_cliente
            WHERE v.status = 'CONCLUIDA'
            ORDER BY v.data_venda DESC, v.id_venda DESC
            LIMIT 5;";

        using var comando = new MySqlCommand(sql, conexao);
        using var leitor = comando.ExecuteReader();

        while (leitor.Read())
        {
            dados.UltimasVendas.Add(new VendaDashboard
            {
                IdVenda = Convert.ToInt32(leitor["id_venda"]),
                DataVenda = Convert.ToDateTime(leitor["data_venda"]),
                Cliente = Convert.ToString(leitor["cliente"]) ?? "Consumidor final",
                FormaPagamento = Convert.ToString(leitor["forma_pagamento"]) ?? "",
                ValorTotal = Convert.ToDecimal(leitor["valor_total"])
            });
        }
    }
}
