
using Papelaria.Conexao;
using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Util;

namespace Papelaria.Forms;

public class FrmMovimentacaoEstoque : Form
{
    private readonly string tipo;

    // CONTROLES
    private readonly ComboBox cmbProduto = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly NumericUpDown nudQtd = new()
    {
        Minimum = 1,
        Maximum = 999999,
        Value = 1
    };

    private readonly ComboBox cmbMotivo = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly TextBox txtObservacao = new()
    {
        MaxLength = 500,
        Multiline = true,
        ScrollBars = ScrollBars.Vertical
    };

    private readonly Label lblEstoque = new()
    {
        Text = "-",
        AutoSize = true,
        ForeColor = Tema.Texto,
        Font = new Font("Segoe UI", 14F, FontStyle.Bold)
    };

    private readonly ComboBox cmbFiltro = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly DataGridView grid = new();

    private readonly Button btnRegistrar =
        Tema.Botao("Registrar", Tema.Sucesso, 15, 205, 170);

    private readonly Button btnLimpar =
        Tema.Botao("Limpar", Tema.Primaria, 195, 205);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 735, 205);

    private List<Produto> produtos = new();

    private readonly MovimentacaoEstoqueDAO movimentacaoDAO =
        new(ConexaoMySQL.ConnectionString);

    // CONSTRUTOR
    public FrmMovimentacaoEstoque(string tipo)
    {
        if (tipo != "Entrada" && tipo != "Saída")
        {
            throw new ArgumentException(
                "O tipo deve ser Entrada ou Saída.");
        }

        this.tipo = tipo;

        Text = "Movimentação de Estoque";

        btnRegistrar.Text = tipo == "Entrada"
            ? "Registrar entrada"
            : "Registrar saída";

        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(900, 700);
        MinimumSize = new Size(916, 740);
        StartPosition = FormStartPosition.CenterParent;

        CarregarProdutos();
        CarregarMotivos();
        MontarTela();
        CarregarGrid();
        LimparCampos();
    }

    // CARREGAR PRODUTOS
    private void CarregarProdutos()
    {
        produtos = FrmProdutos.ListarProdutos("", 0);

        cmbProduto.Items.Clear();
        cmbProduto.Items.AddRange(produtos.ToArray());

        cmbFiltro.Items.Clear();

        cmbFiltro.Items.Add(new Produto
        {
            Id = 0,
            Nome = "Todos os produtos"
        });

        cmbFiltro.Items.AddRange(produtos.ToArray());

        cmbFiltro.SelectedIndex = 0;
    }

    // CARREGAR MOTIVOS
    private void CarregarMotivos()
    {
        cmbMotivo.Items.Clear();

        if (tipo == "Entrada")
        {
            cmbMotivo.Items.AddRange(new object[]
            {
                "Compra de fornecedor",
                "Devolução de cliente",
                "Ajuste de estoque",
                "Outro"
            });
        }
        else
        {
            cmbMotivo.Items.AddRange(new object[]
            {
                "Perda",
                "Quebra",
                "Uso interno",
                "Ajuste de estoque",
                "Outro"
            });
        }
    }

    // MONTAR TELA
    private void MontarTela()
    {
        Controls.Add(Tema.Cabecalho(
            tipo == "Entrada"
                ? "Entrada de Estoque"
                : "Saída de Estoque",
            tipo == "Entrada"
                ? "Registre a chegada de produtos"
                : "Registre a retirada de produtos"));

        // CARTÃO DO FORMULÁRIO
        var cardForm = Tema.Cartao(20, 92, 860, 260);

        cardForm.Controls.Add(Tema.Rotulo(
            "Produto *", 15, 15));

        cardForm.Controls.Add(Tema.Rotulo(
            "Quantidade *", 410, 15));

        cardForm.Controls.Add(Tema.Rotulo(
            "Estoque atual do produto", 595, 15));

        cardForm.Controls.Add(Tema.Rotulo(
            "Motivo *", 15, 78));

        cardForm.Controls.Add(Tema.Rotulo(
            "Observação (opcional)", 15, 137));

        Tema.Posicionar(cmbProduto, 15, 38, 380);
        Tema.Posicionar(nudQtd, 410, 38, 170);

        lblEstoque.Location = new Point(595, 35);

        Tema.Posicionar(cmbMotivo, 15, 101, 830);

        txtObservacao.Location = new Point(15, 160);
        txtObservacao.Size = new Size(830, 38);

        txtObservacao.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        btnFechar.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        cardForm.Controls.AddRange(new Control[]
        {
            cmbProduto,
            nudQtd,
            cmbMotivo,
            txtObservacao,
            lblEstoque,
            btnRegistrar,
            btnLimpar,
            btnFechar
        });

        Controls.Add(cardForm);

        // CARTÃO DO HISTÓRICO
        var cardHist = Tema.Cartao(20, 365, 860, 310);

        cardHist.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        var lblHist = new Label
        {
            Text = tipo == "Entrada"
                ? "Histórico de entradas"
                : "Histórico de saídas",

            Font = Tema.FonteNegrito,
            ForeColor = Tema.Texto,
            Location = new Point(15, 18),
            AutoSize = true
        };

        Tema.Posicionar(cmbFiltro, 590, 14, 255);

        cmbFiltro.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 55);
        grid.Size = new Size(830, 240);

        grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardHist.Controls.AddRange(new Control[]
        {
            lblHist,
            cmbFiltro,
            grid
        });

        Controls.Add(cardHist);

        // EVENTOS
        cmbProduto.SelectedIndexChanged +=
            (_, _) => AtualizarEstoqueAtual();

        cmbFiltro.SelectedIndexChanged +=
            (_, _) => CarregarGrid();

        grid.CellFormatting += Grid_CellFormatting;

        btnRegistrar.Click += BtnRegistrar_Click;

        btnLimpar.Click +=
            (_, _) => LimparCampos();

        btnFechar.Click +=
            (_, _) => Close();
    }

    // CARREGAR HISTÓRICO DO BANCO
    private void CarregarGrid()
    {
        try
        {
            int produtoId = 0;

            if (cmbFiltro.SelectedItem is Produto filtro)
                produtoId = filtro.Id;

            List<MovimentacaoEstoque> lista =
                movimentacaoDAO.Listar(produtoId, tipo);

            grid.DataSource = null;
            grid.AutoGenerateColumns = true;
            grid.DataSource = lista;

            ConfigurarColunas();

            grid.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar movimentações:\n" + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // CONFIGURAR COLUNAS DO HISTÓRICO
    private void ConfigurarColunas()
    {
        if (grid == null || grid.Columns.Count == 0)
            return;

        ConfigurarColuna("Id", "Código", 65);
        ConfigurarColuna("ProdutoNome", "Produto");
        ConfigurarColuna("UsuarioNome", "Responsável");
        ConfigurarColuna("Tipo", "Tipo");
        ConfigurarColuna("Quantidade", "Quantidade");
        ConfigurarColuna("Motivo", "Motivo");
        ConfigurarColuna("Observacao", "Observação");
        ConfigurarColuna("EstoqueApos", "Estoque após");
        ConfigurarColuna("Data", "Data");

        if (grid.Columns.Contains("ProdutoId"))
            grid.Columns["ProdutoId"]!.Visible = false;

        if (grid.Columns.Contains("UsuarioId"))
            grid.Columns["UsuarioId"]!.Visible = false;

        if (grid.Columns.Contains("Data"))
        {
            grid.Columns["Data"]!.DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";
        }

        grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.DisplayedCells;
    }

    // CONFIGURAR UMA COLUNA INDIVIDUALMENTE
    private void ConfigurarColuna(
        string nome,
        string titulo,
        int largura = 0)
    {
        if (!grid.Columns.Contains(nome))
            return;

        DataGridViewColumn? coluna = grid.Columns[nome];

        if (coluna == null)
            return;

        coluna.HeaderText = titulo;

        if (largura > 0)
        {
            coluna.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            coluna.Width = largura;
        }
    }

    // COLORIR ENTRADAS E SAÍDAS
    private void Grid_CellFormatting(
        object? sender,
        DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
            return;

        if (grid.Columns[e.ColumnIndex].Name != "Tipo")
            return;

        e.CellStyle.ForeColor =
            e.Value as string == "Entrada"
                ? Tema.Sucesso
                : Tema.Perigo;

        e.CellStyle.Font = Tema.FonteNegrito;
    }

    // ATUALIZAR ESTOQUE EXIBIDO
    private void AtualizarEstoqueAtual()
    {
        if (cmbProduto.SelectedItem is Produto produto)
        {
            lblEstoque.Text = $"{produto.Estoque} un.";

            lblEstoque.ForeColor =
                produto.Estoque <= produto.EstoqueMinimo
                    ? Tema.Perigo
                    : Tema.Texto;
        }
        else
        {
            lblEstoque.Text = "-";
            lblEstoque.ForeColor = Tema.Texto;
        }
    }

    // LIMPAR CAMPOS
    private void LimparCampos()
    {
        cmbProduto.SelectedIndex = -1;
        nudQtd.Value = 1;
        cmbMotivo.SelectedIndex = -1;
        txtObservacao.Clear();

        AtualizarEstoqueAtual();

        cmbProduto.Focus();
    }

    // VALIDAR CAMPOS
    private bool ValidarCampos()
    {
        if (cmbProduto.SelectedItem is not Produto)
        {
            Aviso("Selecione o produto.", cmbProduto);
            return false;
        }

        if (nudQtd.Value <= 0)
        {
            Aviso(
                "Informe uma quantidade maior que zero.",
                nudQtd);

            return false;
        }

        if (cmbMotivo.SelectedIndex < 0)
        {
            Aviso(
                "Selecione o motivo da movimentação.",
                cmbMotivo);

            return false;
        }

        if (Sessao.UsuarioId <= 0)
        {
            MessageBox.Show(
                "Não foi possível identificar o usuário logado. Faça login novamente.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        return true;
    }

    // MENSAGEM DE VALIDAÇÃO
    private static void Aviso(string mensagem, Control campo)
    {
        MessageBox.Show(
            mensagem,
            "Atenção",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        campo.Focus();
    }

    // REGISTRAR MOVIMENTAÇÃO
    private void BtnRegistrar_Click(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        try
        {
            var produto = (Produto)cmbProduto.SelectedItem!;

            var movimentacao = new MovimentacaoEstoque
            {
                ProdutoId = produto.Id,
                ProdutoNome = produto.Nome,
                UsuarioId = Sessao.UsuarioId,
                UsuarioNome = Sessao.UsuarioNome,
                Tipo = tipo,
                Quantidade = (int)nudQtd.Value,
                Motivo = cmbMotivo.SelectedItem!.ToString()!,
                Observacao = txtObservacao.Text.Trim(),
                Data = DateTime.Now
            };

            // REGISTRAR NO BANCO
            movimentacaoDAO.Registrar(movimentacao);

            // ATUALIZAR SALDO DO PRODUTO
            var estoqueDAO =
                new EstoqueDAO(ConexaoMySQL.ConnectionString);

            produto.Estoque =
                estoqueDAO.ConsultarEstoque(produto.Id)
                ?? produto.Estoque;

            AtualizarEstoqueAtual();

            MessageBox.Show(
                tipo == "Entrada"
                    ? "Entrada registrada com sucesso!"
                    : "Saída registrada com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CarregarGrid();
            LimparCampos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao registrar movimentação:\n" + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
