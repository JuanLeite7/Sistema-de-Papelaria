
using Papelaria.Model;
using Papelaria.Util;

namespace Papelaria.Forms;

public class FrmConsultaEstoque : Form
{
    // ---------- CONTROLES ----------

    private readonly TextBox txtPesquisa = new()
    {
        PlaceholderText = "Digite o nome do produto..."
    };

    private readonly ComboBox cmbCategoria = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly CheckBox chkEstoqueBaixo = new()
    {
        Text = "Com estoque baixo",
        AutoSize = true
    };

    private readonly Label lblResumo = new()
    {
        AutoSize = true,
        Font = Tema.FonteNegrito
    };

    private readonly DataGridView grid = new();

    private readonly Button btnEntrada =
        Tema.Botao("Registrar entrada", Tema.Sucesso, 20, 560, 170);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 770, 560);

    public FrmConsultaEstoque()
    {
        Text = "Consultar Estoque";
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;

        ClientSize = new Size(900, 620);
        MinimumSize = new Size(916, 660);

        StartPosition = FormStartPosition.CenterParent;

        CarregarCategorias();
        MontarTela();
        CarregarGrid();
    }

    // ---------- CATEGORIAS ----------

    private void CarregarCategorias()
    {
        cmbCategoria.Items.Clear();

        cmbCategoria.Items.Add(
            new Categoria
            {
                Id = 0,
                Nome = "Todas as categorias"
            }
        );

        cmbCategoria.Items.AddRange(
            ListarCategorias().ToArray()
        );

        cmbCategoria.SelectedIndex = 0;
    }

    // ---------- MONTAGEM DA TELA ----------

    private void MontarTela()
    {
        Controls.Add(
            Tema.Cabecalho(
                "Consultar Estoque",
                "Veja a quantidade disponível de cada produto"
            )
        );

        var cardLista = Tema.Cartao(20, 92, 860, 450);

        cardLista.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardLista.Controls.Add(
            Tema.Rotulo(
                "Pesquisar por nome do produto",
                15,
                6
            )
        );

        cardLista.Controls.Add(
            Tema.Rotulo("Categoria", 330, 6)
        );

        Tema.Campo(txtPesquisa, 15, 26, 300);

        Tema.Posicionar(
            cmbCategoria,
            330,
            26,
            220
        );

        chkEstoqueBaixo.Font = Tema.Fonte;
        chkEstoqueBaixo.Location = new Point(570, 29);

        lblResumo.Location = new Point(15, 62);

        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 90);
        grid.Size = new Size(830, 345);

        grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardLista.Controls.AddRange(new Control[]
        {
            txtPesquisa,
            cmbCategoria,
            chkEstoqueBaixo,
            lblResumo,
            grid
        });

        Controls.Add(cardLista);

        btnEntrada.Anchor =
            AnchorStyles.Bottom |
            AnchorStyles.Left;

        btnFechar.Anchor =
            AnchorStyles.Bottom |
            AnchorStyles.Right;

        Controls.Add(btnEntrada);
        Controls.Add(btnFechar);

        // ---------- EVENTOS ----------

        txtPesquisa.TextChanged +=
            (_, _) => CarregarGrid();

        cmbCategoria.SelectedIndexChanged +=
            (_, _) => CarregarGrid();

        chkEstoqueBaixo.CheckedChanged +=
            (_, _) => CarregarGrid();

        grid.CellFormatting += Grid_CellFormatting;

        btnEntrada.Click += BtnEntrada_Click;

        btnFechar.Click += (_, _) => Close();
    }

    // ---------- CARREGAR GRID ----------

    private void CarregarGrid()
    {
        try
        {
            int categoriaId =
                cmbCategoria.SelectedItem is Categoria cat
                    ? cat.Id
                    : 0;

            var lista = ListarEstoque(
                txtPesquisa.Text.Trim(),
                categoriaId,
                chkEstoqueBaixo.Checked
            );

            grid.AutoGenerateColumns = true;
            grid.DataSource = null;
            grid.DataSource = lista;

            // Configuração das colunas

            if (grid.Columns["ProdutoId"] is { } colId)
                colId.Visible = false;

            if (grid.Columns["Produto"] is { } colProduto)
                colProduto.HeaderText = "Produto";

            if (grid.Columns["Categoria"] is { } colCategoria)
                colCategoria.HeaderText = "Categoria";

            if (grid.Columns["Estoque"] is { } colEstoque)
                colEstoque.HeaderText = "Quantidade";

            if (grid.Columns["Minimo"] is { } colMinimo)
                colMinimo.HeaderText = "Estoque mín.";

            if (grid.Columns["Situacao"] is { } colSituacao)
                colSituacao.HeaderText = "Situação";

            grid.ClearSelection();

            // Resumo do estoque

            int semEstoque = lista.Count(
                p => p.Situacao == "Sem estoque"
            );

            int baixos = lista.Count(
                p => p.Situacao == "Baixo"
            );

            int normais = lista.Count(
                p => p.Situacao == "Normal"
            );

            lblResumo.Text =
                $"{lista.Count} produto(s) listado(s)  |  " +
                $"{semEstoque} sem estoque  |  " +
                $"{baixos} com estoque baixo  |  " +
                $"{normais} normal(is)";

            lblResumo.ForeColor =
                semEstoque > 0 || baixos > 0
                    ? Tema.Perigo
                    : Tema.Sucesso;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar a consulta: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ---------- FORMATAÇÃO DA SITUAÇÃO ----------

    private void Grid_CellFormatting(
        object? sender,
        DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
            return;

        if (grid.Columns[e.ColumnIndex].Name != "Situacao")
            return;

        string situacao = e.Value?.ToString() ?? "";

        e.CellStyle.ForeColor = situacao switch
        {
            "Sem estoque" => Tema.Perigo,
            "Baixo" => Tema.Alerta,
            _ => Tema.Sucesso
        };

        e.CellStyle.Font = Tema.FonteNegrito;
    }

    // ---------- REGISTRAR ENTRADA ----------

    private void BtnEntrada_Click(
        object? sender,
        EventArgs e)
    {
        using var tela = new FrmMovimentacaoEstoque("Entrada");

        tela.ShowDialog(this);

        // Atualiza a consulta depois da movimentação.

        CarregarGrid();
    }

    // ---------- ACESSO AOS DADOS ----------

    private static List<Categoria> ListarCategorias()
    {
        return FrmCategorias.ListarCategorias("");
    }

    private static List<ItemEstoque> ListarEstoque(
        string filtro,
        int categoriaId,
        bool somenteBaixo)
    {
        return FrmProdutos.ListarProdutos(
                filtro,
                categoriaId
            )
            .Where(p =>
                !somenteBaixo ||
                p.Estoque <= p.EstoqueMinimo
            )
            .OrderBy(p => p.Nome)
            .Select(p => new ItemEstoque
            {
                ProdutoId = p.Id,
                Produto = p.Nome,
                Categoria = p.CategoriaNome,
                Estoque = p.Estoque,
                Minimo = p.EstoqueMinimo,

                Situacao = p.Estoque == 0
                    ? "Sem estoque"
                    : p.Estoque <= p.EstoqueMinimo
                        ? "Baixo"
                        : "Normal"
            })
            .ToList();
    }
}

// ---------- MODELO PARA EXIBIÇÃO ----------

public sealed class ItemEstoque
{
    public int ProdutoId { get; set; }

    public string Produto { get; set; } = "";

    public string Categoria { get; set; } = "";

    public int Estoque { get; set; }

    public int Minimo { get; set; }

    public string Situacao { get; set; } = "";
}
