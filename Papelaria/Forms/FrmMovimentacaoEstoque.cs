using Papelaria.Conexao;
using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Util;

namespace Papelaria.Forms;

public class FrmMovimentacaoEstoque : Form
{
    private readonly string tipo; // "Entrada" ou "Saída"

    // ---------- CONTROLES ----------
    private readonly ComboBox cmbProduto = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown nudQtd = new() { Minimum = 1, Maximum = 999999, Value = 1 };
    private readonly TextBox txtMotivo = new() { MaxLength = 150 };
    private readonly Label lblEstoque = new()
    {
        Text = "-",
        AutoSize = true,
        ForeColor = Tema.Texto,
        Font = new Font("Segoe UI", 14F, FontStyle.Bold)
    };

    private readonly ComboBox cmbFiltro = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView grid = new();

    private readonly Button btnRegistrar = Tema.Botao("Registrar", Tema.Sucesso, 15, 155, 170);
    private readonly Button btnLimpar = Tema.Botao("Limpar", Tema.Primaria, 195, 155);
    private readonly Button btnFechar = Tema.Botao("Fechar", Tema.Neutro, 735, 155);

    private List<Produto> produtos = new();

    public FrmMovimentacaoEstoque(string tipo = "Entrada")
    {
        this.tipo = tipo;

        txtMotivo.PlaceholderText = tipo == "Entrada"
        ? "Ex: compra do fornecedor, devolução de cliente..."
        : "Ex: perda, quebra, uso interno, ajuste...";

        Text = tipo == "Entrada" ? "Entrada de Estoque" : "Saída de Estoque";
        btnRegistrar.Text = tipo == "Entrada" ? "Registrar entrada" : "Registrar saída";
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(900, 660);
        MinimumSize = new Size(916, 700);
        StartPosition = FormStartPosition.CenterParent;

        CarregarProdutos(); // antes de ligar os eventos
        MontarTela();
        CarregarGrid();
        LimparCampos();
    }

    // ---------- PRODUTOS (combos) ----------
    private void CarregarProdutos()
    {
        produtos = ListarProdutos();

        cmbProduto.Items.AddRange(produtos.ToArray());

        cmbFiltro.Items.Add(new Produto { Id = 0, Nome = "Todos os produtos" });
        cmbFiltro.Items.AddRange(produtos.ToArray());
        cmbFiltro.SelectedIndex = 0;
    }

    // ---------- MONTAGEM DA TELA ----------
    private void MontarTela()
    {
        Controls.Add(Tema.Cabecalho(
            tipo == "Entrada" ? "Entrada de Estoque" : "Saída de Estoque",
            tipo == "Entrada" ? "Registre a chegada de produtos" : "Registre a retirada de produtos"));

        // Cartão do formulário
        var cardForm = Tema.Cartao(20, 92, 860, 205);

        cardForm.Controls.Add(Tema.Rotulo("Produto *", 15, 15));
        cardForm.Controls.Add(Tema.Rotulo("Quantidade *", 410, 15));
        cardForm.Controls.Add(Tema.Rotulo("Estoque atual do produto", 595, 15));
        cardForm.Controls.Add(Tema.Rotulo("Motivo", 15, 78));
        cardForm.Controls.Add(Tema.Rotulo("* campos obrigatórios", 15, 132));

        Tema.Posicionar(cmbProduto, 15, 38, 380);
        Tema.Posicionar(nudQtd, 410, 38, 170);
        lblEstoque.Location = new Point(595, 35);
        Tema.Campo(txtMotivo, 15, 101, 830);

        btnFechar.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        cardForm.Controls.AddRange(new Control[]
        {
            cmbProduto, nudQtd, txtMotivo, lblEstoque,
            btnRegistrar, btnLimpar, btnFechar
        });
        Controls.Add(cardForm);

        // Cartão do histórico
        var cardHist = Tema.Cartao(20, 310, 860, 330);
        cardHist.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        var lblHist = new Label
        {
            Text = tipo == "Entrada" ? "Histórico de entradas" : "Histórico de saídas",
            Font = Tema.FonteNegrito,
            ForeColor = Tema.Texto,
            Location = new Point(15, 18),
            AutoSize = true
        };
        Tema.Posicionar(cmbFiltro, 590, 14, 255);
        cmbFiltro.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        Tema.EstilizarGrid(grid);
        grid.Location = new Point(15, 55);
        grid.Size = new Size(830, 260);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        cardHist.Controls.AddRange(new Control[] { lblHist, cmbFiltro, grid });
        Controls.Add(cardHist);

        // Eventos
        cmbProduto.SelectedIndexChanged += (_, _) => AtualizarEstoqueAtual();
        cmbFiltro.SelectedIndexChanged += (_, _) => CarregarGrid();
        grid.CellFormatting += Grid_CellFormatting;
        btnRegistrar.Click += BtnRegistrar_Click;
        btnLimpar.Click += (_, _) => LimparCampos();
        btnFechar.Click += (_, _) => Close();
    }

    // ---------- GRID ----------
    private void CarregarGrid()
    {
        try
        {
            int produtoId = cmbFiltro.SelectedItem is Produto filtro ? filtro.Id : 0;

            grid.AutoGenerateColumns = true;
            grid.DataSource = null;
            grid.DataSource = ListarMovimentacoes(produtoId);

            if (grid.Columns["Id"] is { } colId)
            {
                colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                colId.Width = 50;
            }
            if (grid.Columns["ProdutoId"] is { } colProdId) colProdId.Visible = false;
            if (grid.Columns["ProdutoNome"] is { } colProd) colProd.HeaderText = "Produto";
            if (grid.Columns["EstoqueApos"] is { } colApos) colApos.HeaderText = "Estoque após";
            if (grid.Columns["Data"] is { } colData) colData.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            grid.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar movimentações: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Entrada em verde, Saída em vermelho
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Tipo") return;

        e.CellStyle.ForeColor = e.Value as string == "Entrada" ? Tema.Sucesso : Tema.Perigo;
        e.CellStyle.Font = Tema.FonteNegrito;
    }

    // ---------- AÇÕES ----------
    private void AtualizarEstoqueAtual()
    {
        if (cmbProduto.SelectedItem is Produto p)
        {
            lblEstoque.Text = $"{p.Estoque} un.";
            lblEstoque.ForeColor = p.Estoque <= p.EstoqueMinimo ? Tema.Perigo : Tema.Texto;
        }
        else
        {
            lblEstoque.Text = "-";
            lblEstoque.ForeColor = Tema.Texto;
        }
    }

    private void LimparCampos()
    {
        cmbProduto.SelectedIndex = -1;
        nudQtd.Value = 1;
        txtMotivo.Clear();
        cmbProduto.Focus();
    }

    private bool ValidarCampos()
    {
        if (cmbProduto.SelectedItem is not Produto produto)
        {
            Aviso("Selecione o produto.", cmbProduto);
            return false;
        }
        if (nudQtd.Value <= 0)
        {
            Aviso("Informe uma quantidade maior que zero.", nudQtd);
            return false;
        }
        if (tipo == "Saída" && nudQtd.Value > produto.Estoque)
        {
            Aviso($"Estoque insuficiente. Disponível: {produto.Estoque} un.", nudQtd);
            return false;
        }
        return true;
    }

    private static void Aviso(string msg, Control campo)
    {
        MessageBox.Show(msg, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        campo.Focus();
    }

    private void BtnRegistrar_Click(object? sender, EventArgs e)
    {
        if (!ValidarCampos()) return;

        try
        {
            var produto = (Produto)cmbProduto.SelectedItem!;

            var mov = new MovimentacaoEstoque
            {
                ProdutoId = produto.Id,
                ProdutoNome = produto.Nome,
                Tipo = tipo,
                Quantidade = (int)nudQtd.Value,
                Motivo = txtMotivo.Text.Trim(),
                Data = DateTime.Now
            };

            RegistrarMovimentacao(mov, produto);

            MessageBox.Show(
                tipo == "Entrada" ? "Entrada registrada com sucesso!" : "Saída registrada com sucesso!",
                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CarregarGrid();
            LimparCampos();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao registrar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // =====================================================================
    // O saldo do estoque é gravado no banco (EstoqueDAO).
    // O HISTÓRICO ainda é provisório (em memória): não existe tabela de
    // movimentações no papelaria_db.sql. Quando o grupo criar, trocar:
    //   ListarMovimentacoes(produtoId) -> new MovimentacaoDAO().Listar(produtoId, tipo)
    //   e o bancoFake.Add(mov) dentro de RegistrarMovimentacao.
    // =====================================================================
    private static readonly List<MovimentacaoEstoque> bancoFake = new();
    private static int proximoId = 1;

    private static List<Produto> ListarProdutos() => FrmProdutos.ListarProdutos("", 0);

    private List<MovimentacaoEstoque> ListarMovimentacoes(int produtoId)
        => bancoFake
            .Where(m => m.Tipo == tipo && (produtoId == 0 || m.ProdutoId == produtoId))
            .OrderByDescending(m => m.Data)
            .ToList();

    private static void RegistrarMovimentacao(MovimentacaoEstoque mov, Produto produto)
    {
        var estoqueDao = new EstoqueDAO(ConexaoMySQL.ConnectionString);

        if (mov.Tipo == "Entrada")
            estoqueDao.RegistrarEntrada(mov.ProdutoId, mov.Quantidade);
        else
            estoqueDao.RegistrarSaida(mov.ProdutoId, mov.Quantidade);

        // saldo real vindo do banco (o objeto é o mesmo que está nos combos)
        produto.Estoque = estoqueDao.ConsultarEstoque(produto.Id) ?? produto.Estoque;
        mov.EstoqueApos = produto.Estoque;

        mov.Id = proximoId++;
        bancoFake.Add(mov);
    }
}