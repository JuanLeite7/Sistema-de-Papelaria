using Papelaria.Model;
using Papelaria.Util;

namespace Papelaria.Forms;

public class FrmConsultaEstoque : Form
{
    // ---------- CONTROLES ----------
    private readonly TextBox txtPesquisa = new() { PlaceholderText = "Digite o nome do produto..." };
    private readonly ComboBox cmbCategoria = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox chkEstoqueBaixo = new() { Text = "Com estoque baixo", AutoSize = true };
    private readonly Label lblResumo = new() { AutoSize = true, Font = Tema.FonteNegrito };
    private readonly DataGridView grid = new();

    private readonly Button btnEntrada = Tema.Botao("Registrar entrada", Tema.Sucesso, 20, 560, 170);
    private readonly Button btnFechar = Tema.Botao("Fechar", Tema.Neutro, 770, 560);

    public FrmConsultaEstoque()
    {
        Text = "Consultar Estoque";
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(900, 620);
        MinimumSize = new Size(916, 660);
        StartPosition = FormStartPosition.CenterParent;

        CarregarCategorias(); // antes de ligar os eventos
        MontarTela();
        CarregarGrid();
    }

    // ---------- CATEGORIAS (filtro) ----------
    private void CarregarCategorias()
    {
        cmbCategoria.Items.Add(new Categoria { Id = 0, Nome = "Todas as categorias" });
        cmbCategoria.Items.AddRange(ListarCategorias().ToArray());
        cmbCategoria.SelectedIndex = 0;
    }

    // ---------- MONTAGEM DA TELA ----------
    private void MontarTela()
    {
        Controls.Add(Tema.Cabecalho("Consultar Estoque", "Veja a quantidade disponível de cada produto"));

        var cardLista = Tema.Cartao(20, 92, 860, 450);
        cardLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        cardLista.Controls.Add(Tema.Rotulo("Pesquisar por nome do produto", 15, 6));
        cardLista.Controls.Add(Tema.Rotulo("Categoria", 330, 6));

        Tema.Campo(txtPesquisa, 15, 26, 300);
        Tema.Posicionar(cmbCategoria, 330, 26, 220);
        chkEstoqueBaixo.Font = Tema.Fonte;
        chkEstoqueBaixo.Location = new Point(570, 29);

        lblResumo.Location = new Point(15, 62);

        Tema.EstilizarGrid(grid);
        grid.Location = new Point(15, 90);
        grid.Size = new Size(830, 345);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        cardLista.Controls.AddRange(new Control[] { txtPesquisa, cmbCategoria, chkEstoqueBaixo, lblResumo, grid });
        Controls.Add(cardLista);

        btnEntrada.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnFechar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        Controls.Add(btnEntrada);
        Controls.Add(btnFechar);

        // Eventos
        txtPesquisa.TextChanged += (_, _) => CarregarGrid();
        cmbCategoria.SelectedIndexChanged += (_, _) => CarregarGrid();
        chkEstoqueBaixo.CheckedChanged += (_, _) => CarregarGrid();
        grid.CellFormatting += Grid_CellFormatting;
        btnEntrada.Click += BtnEntrada_Click;
        btnFechar.Click += (_, _) => Close();
    }

    // ---------- GRID ----------
    private void CarregarGrid()
    {
        try
        {
            int categoriaId = cmbCategoria.SelectedItem is Categoria cat ? cat.Id : 0;
            var lista = ListarEstoque(txtPesquisa.Text.Trim(), categoriaId, chkEstoqueBaixo.Checked);

            grid.AutoGenerateColumns = true;
            grid.DataSource = null;
            grid.DataSource = lista;

            if (grid.Columns["ProdutoId"] is { } colId) colId.Visible = false;
            if (grid.Columns["Minimo"] is { } colMin) colMin.HeaderText = "Estoque mín.";
            if (grid.Columns["Situacao"] is { } colSit) colSit.HeaderText = "Situação";

            grid.ClearSelection();

            int baixos = lista.Count(i => i.Situacao != "Normal");
            lblResumo.Text = $"{lista.Count} produto(s) listado(s)  |  {baixos} com estoque baixo";
            lblResumo.ForeColor = baixos > 0 ? Tema.Perigo : Tema.Sucesso;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar a consulta: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // "Sem estoque" em vermelho, "Baixo" em laranja, "Normal" em verde
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Situacao") return;

        e.CellStyle.ForeColor = e.Value as string switch
        {
            "Sem estoque" => Tema.Perigo,
            "Baixo" => Tema.Alerta,
            _ => Tema.Sucesso
        };
        e.CellStyle.Font = Tema.FonteNegrito;
    }

    // ---------- AÇÕES ----------
    private void BtnEntrada_Click(object? sender, EventArgs e)
    {
        using var tela = new FrmMovimentacaoEstoque("Entrada");
        tela.ShowDialog(this);
        CarregarGrid(); // o estoque pode ter mudado
    }

    // ---------- DADOS ----------
    private static List<Categoria> ListarCategorias() => FrmCategorias.ListarCategorias("");

    private static List<ItemEstoque> ListarEstoque(string filtro, int categoriaId, bool somenteBaixo)
        => FrmProdutos.ListarProdutos(filtro, categoriaId)
            .Where(p => !somenteBaixo || p.Estoque <= p.EstoqueMinimo)
            .OrderBy(p => p.Nome)
            .Select(p => new ItemEstoque
            {
                ProdutoId = p.Id,
                Produto = p.Nome,
                Categoria = p.CategoriaNome,
                Estoque = p.Estoque,
                Minimo = p.EstoqueMinimo,
                Situacao = p.Estoque == 0 ? "Sem estoque"
                         : p.Estoque <= p.EstoqueMinimo ? "Baixo"
                         : "Normal"
            })
            .ToList();
}

/// <summary>Linha da consulta (só pra exibir no grid).</summary>
public sealed class ItemEstoque
{
    public int ProdutoId { get; set; }
    public string Produto { get; set; } = "";
    public string Categoria { get; set; } = "";
    public int Estoque { get; set; }
    public int Minimo { get; set; }
    public string Situacao { get; set; } = "";
}