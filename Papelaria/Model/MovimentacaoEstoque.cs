
namespace Papelaria.Model;

public class MovimentacaoEstoque
{
    public int Id { get; set; }

    public DateTime Data { get; set; } = DateTime.Now;

    public int ProdutoId { get; set; }

    public string ProdutoNome { get; set; } = "";

    public int UsuarioId { get; set; }

    public string UsuarioNome { get; set; } = "";

    public string Tipo { get; set; } = "Entrada";

    public int Quantidade { get; set; }

    public int EstoqueApos { get; set; }

    public string Motivo { get; set; } = "";

    public string Observacao { get; set; } = "";
}
