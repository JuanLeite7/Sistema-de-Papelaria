namespace Papelaria.Model;

public class DashboardDados
{
    public int ProdutosAtivos { get; set; }
    public int VendasHoje { get; set; }
    public decimal FaturamentoHoje { get; set; }
    public int EstoqueBaixo { get; set; }
    public int ClientesCadastrados { get; set; }

    public List<VendaDashboard> UltimasVendas { get; set; } = new();
    public List<PontoGraficoDashboard> VendasUltimosSeteDias { get; set; } = new();
}

public class VendaDashboard
{
    public int IdVenda { get; set; }
    public DateTime DataVenda { get; set; }
    public string Cliente { get; set; } = "";
    public string FormaPagamento { get; set; } = "";
    public decimal ValorTotal { get; set; }
}

public class PontoGraficoDashboard
{
    public DateTime Data { get; set; }
    public decimal Faturamento { get; set; }
}
