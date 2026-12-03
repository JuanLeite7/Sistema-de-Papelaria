
using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Util;
using Papelaria.Conexao;

namespace Papelaria.Forms;

public class FrmNovaCompra : Form
{
    private readonly FornecedorDAO fornecedorDAO =
        new(ConexaoMySQL.ConnectionString);

    private readonly ProdutoDAO produtoDAO =
        new(ConexaoMySQL.ConnectionString);

    private readonly PedidoCompraDAO pedidoDAO =
        new(ConexaoMySQL.ConnectionString);

    private readonly List<ItemPedidoCompra> itens = new();

    private readonly ComboBox cmbFornecedor = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly ComboBox cmbProduto = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly DateTimePicker dtpData = new()
    {
        Format = DateTimePickerFormat.Short
    };

    private readonly NumericUpDown nudQuantidade = new()
    {
        Minimum = 1,
        Maximum = 999999,
        Value = 1
    };

    private readonly NumericUpDown nudPreco = new()
    {
        Minimum = 0,
        Maximum = 999999,
        DecimalPlaces = 2,
        ThousandsSeparator = true
    };

    private readonly Label lblEstoque = new()
    {
        AutoSize = true,
        ForeColor = Tema.TextoSuave
    };

    private readonly Label lblTotal = new()
    {
        Text = "Total: R$ 0,00",
        AutoSize = true,
        Font = new Font("Segoe UI", 16F, FontStyle.Bold),
        ForeColor = Tema.Primaria
    };

    private readonly DataGridView grid = new();

    private readonly Button btnAdicionar =
        Tema.Botao("Adicionar produto", Tema.Primaria, 20, 150, 190, 42);

    private readonly Button btnRemover =
        Tema.Botao("Remover item", Tema.Perigo, 220, 150, 160, 42);

    private readonly Button btnSalvar =
        Tema.Botao("Registrar pedido", Tema.Sucesso, 660, 150, 190, 42);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 20, 150, 120, 42);

    public FrmNovaCompra()
    {
        Text = "Novo Pedido de Compra";
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;

        ClientSize = new Size(950, 720);
        MinimumSize = new Size(966, 759);
        StartPosition = FormStartPosition.CenterParent;

        MontarTela();
        CarregarDados();

        btnAdicionar.Click += BtnAdicionar_Click;
        btnRemover.Click += BtnRemover_Click;
        btnSalvar.Click += BtnSalvar_Click;
        btnFechar.Click += (_, _) => Close();

        cmbProduto.SelectedIndexChanged += (_, _) =>
            AtualizarEstoqueProduto();
    }

    private void MontarTela()
    {
        Controls.Add(
            Tema.Cabecalho(
                "Novo Pedido de Compra",
                "Registre pedidos de reposição para seus fornecedores"
            )
        );

        // DADOS DO PEDIDO

        var cardDados = Tema.Cartao(20, 95, 890, 190);

        cardDados.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        cardDados.Controls.Add(Tema.Rotulo("Fornecedor *", 20, 12));
        cardDados.Controls.Add(Tema.Rotulo("Data do pedido", 500, 12));

        Tema.Posicionar(cmbFornecedor, 20, 40, 440);
        Tema.Posicionar(dtpData, 500, 40, 180);

        cardDados.Controls.AddRange(new Control[]
        {
            cmbFornecedor,
            dtpData
        });

        Controls.Add(cardDados);

        // ADICIONAR PRODUTOS

        var cardProdutos = Tema.Cartao(20, 300, 890, 220);

        cardProdutos.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        cardProdutos.Controls.Add(Tema.Rotulo("Produto *", 20, 10));
        cardProdutos.Controls.Add(Tema.Rotulo("Quantidade *", 400, 10));
        cardProdutos.Controls.Add(Tema.Rotulo("Preço de compra (R$) *", 550, 10));

        Tema.Posicionar(cmbProduto, 20, 38, 350);
        Tema.Posicionar(nudQuantidade, 400, 38, 120);
        Tema.Posicionar(nudPreco, 550, 38, 180);

        lblEstoque.Location = new Point(20, 78);

        cardProdutos.Controls.AddRange(new Control[]
        {
            cmbProduto,
            nudQuantidade,
            nudPreco,
            lblEstoque,
            btnAdicionar
        });

        btnAdicionar.Location = new Point(20, 120);

        Controls.Add(cardProdutos);

        // LISTA DE ITENS

        var cardLista = Tema.Cartao(20, 535, 890, 135);

        cardLista.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 12);
        grid.Size = new Size(860, 85);
        grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        grid.AllowUserToAddRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoGenerateColumns = false;

        grid.Columns.Add("ProdutoId", "Código");
        grid.Columns.Add("Produto", "Produto");
        grid.Columns.Add("Quantidade", "Quantidade");
        grid.Columns.Add("Preco", "Preço unitário");
        grid.Columns.Add("Subtotal", "Subtotal");

        grid.Columns["ProdutoId"]!.Width = 65;
        grid.Columns["Produto"]!.AutoSizeMode =
            DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns["Quantidade"]!.Width = 100;
        grid.Columns["Preco"]!.Width = 130;
        grid.Columns["Subtotal"]!.Width = 130;

        cardLista.Controls.Add(grid);
        Controls.Add(cardLista);

        // RODAPÉ

        var rodape = new Panel
        {
            Location = new Point(20, 675),
            Size = new Size(890, 45),
            Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right,
            BackColor = Tema.Fundo
        };

        lblTotal.Location = new Point(0, 5);

        btnRemover.Location = new Point(360, 0);
        btnFechar.Location = new Point(535, 0);
        btnSalvar.Location = new Point(680, 0);

        rodape.Controls.AddRange(new Control[]
        {
            lblTotal,
            btnRemover,
            btnFechar,
            btnSalvar
        });

        Controls.Add(rodape);
    }

    // CARREGAR FORNECEDORES E PRODUTOS

    private void CarregarDados()
    {
        try
        {
            cmbFornecedor.Items.Clear();

            cmbFornecedor.Items.AddRange(
                fornecedorDAO.ListarTodos().ToArray()
            );

            cmbFornecedor.DisplayMember = "Nome";

            cmbProduto.Items.Clear();

            cmbProduto.Items.AddRange(
                produtoDAO.ListarAtivos().ToArray()
            );

            cmbProduto.DisplayMember = "Nome";

            if (cmbFornecedor.Items.Count > 0)
                cmbFornecedor.SelectedIndex = 0;

            if (cmbProduto.Items.Count > 0)
                cmbProduto.SelectedIndex = 0;

            AtualizarEstoqueProduto();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar dados: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // MOSTRAR ESTOQUE ATUAL

    private void AtualizarEstoqueProduto()
    {
        if (cmbProduto.SelectedItem is Produto produto)
        {
            lblEstoque.Text =
                $"Estoque atual: {produto.Estoque} unidade(s)";
        }
        else
        {
            lblEstoque.Text = "Nenhum produto disponível.";
        }
    }

    // ADICIONAR PRODUTO AO PEDIDO

    private void BtnAdicionar_Click(object? sender, EventArgs e)
    {
        if (cmbProduto.SelectedItem is not Produto produto)
        {
            MessageBox.Show("Selecione um produto.");
            return;
        }

        int quantidade = (int)nudQuantidade.Value;

        decimal preco = nudPreco.Value;

        if (preco <= 0)
        {
            MessageBox.Show(
                "Informe um preço de compra maior que zero.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            nudPreco.Focus();
            return;
        }

        var item = new ItemPedidoCompra
        {
            ProdutoId = produto.Id,
            Quantidade = quantidade,
            PrecoUnitario = preco
        };

        itens.Add(item);

        grid.Rows.Add(
            produto.Id,
            produto.Nome,
            quantidade,
            preco.ToString("C2"),
            item.Subtotal.ToString("C2")
        );

        AtualizarTotal();

        nudQuantidade.Value = 1;
        nudPreco.Value = 0;
        cmbProduto.Focus();
    }

    // REMOVER PRODUTO DO PEDIDO

    private void BtnRemover_Click(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecione um produto para remover.");
            return;
        }

        int indice = grid.SelectedRows[0].Index;

        if (indice >= 0 && indice < itens.Count)
        {
            itens.RemoveAt(indice);
            grid.Rows.RemoveAt(indice);
            AtualizarTotal();
        }
    }

    // ATUALIZAR VALOR TOTAL

    private void AtualizarTotal()
    {
        decimal total = itens.Sum(item => item.Subtotal);

        lblTotal.Text = $"Total: {total:C2}";
    }

    // REGISTRAR PEDIDO NO BANCO

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (cmbFornecedor.SelectedItem is not Fornecedor fornecedor)
        {
            MessageBox.Show("Selecione um fornecedor.");
            return;
        }

        if (itens.Count == 0)
        {
            MessageBox.Show(
                "Adicione pelo menos um produto ao pedido.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        if (Sessao.UsuarioId <= 0)
        {
            MessageBox.Show(
                "Não foi possível identificar o usuário logado."
            );

            return;
        }

        var confirmacao = MessageBox.Show(
            "Deseja registrar este pedido de compra?",
            "Confirmar pedido",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (confirmacao != DialogResult.Yes)
            return;

        try
        {
            var pedido = new PedidoCompra
            {
                FornecedorId = fornecedor.Id,
                UsuarioId = Sessao.UsuarioId,
                DataPedido = dtpData.Value,
                Status = "PENDENTE",
                Itens = itens.ToList()
            };

            int pedidoId = pedidoDAO.Registrar(pedido);

            MessageBox.Show(
                $"Pedido nº {pedidoId} registrado com sucesso!\n\n" +
                "Status: PENDENTE",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao registrar pedido: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
