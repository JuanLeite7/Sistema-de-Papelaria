using System.ComponentModel;
using Papelaria.Model;
using Papelaria.Util;
using Papelaria.Conexao;
using Papelaria.DAO;

namespace Papelaria.Forms;

public class FrmNovaVenda : Form
{

    // ---------- CONTROLES ----------
    private readonly ComboBox cmbCliente = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cmbProduto = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown nudQtd = new() { Minimum = 1, Maximum = 999999, Value = 1 };
    private readonly Label lblInfoProduto = new() { AutoSize = true, ForeColor = Tema.TextoSuave };
    private readonly Button btnAdicionar = Tema.Botao("Adicionar", Tema.Primaria, 790, 31, 155, 38);
    private readonly Button btnNovoCliente = Tema.Botao("Novo cliente", Tema.Primaria, 830, 22, 150, 38);
    private readonly Button btnSalvar = Tema.Botao("Salvar venda", Tema.Primaria, 495, 95, 140, 42);
    private int vendaId;       // 0 = venda nova; >0 = venda pendente em edição
    private bool alterado;     // true quando há mudanças não salvas

    private readonly DataGridView grid = new();
    private readonly BindingList<ItemVenda> carrinho = new();

    private readonly ComboBox cmbPagamento = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown nudDesconto = new() { DecimalPlaces = 2, ThousandsSeparator = true, Maximum = 0 };
    private readonly Label lblSubtotal = new() { AutoSize = true, ForeColor = Tema.TextoSuave, Font = Tema.Fonte };
    private readonly Label lblTotal = new()
    {
        AutoSize = true,
        ForeColor = Tema.Sucesso,
        Font = new Font("Segoe UI", 22F, FontStyle.Bold)
    };

    private readonly Button btnFinalizar = Tema.Botao("Finalizar venda", Tema.Sucesso, 15, 95, 180, 42);
    private readonly Button btnRemover = Tema.Botao("Remover item", Tema.Perigo, 205, 95, 140, 42);
    private readonly Button btnLimpar = Tema.Botao("Limpar tudo", Tema.Alerta, 355, 95, 130, 42);
    private readonly Button btnFechar = Tema.Botao("Fechar", Tema.Neutro, 825, 95, 120, 42);
    private readonly VendaDAO vendaDao = new(ConexaoMySQL.ConnectionString);

    public FrmNovaVenda(int vendaPendenteId = 0)
    {
        Text = "Nova Venda";
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(1000, 720);
        MinimumSize = new Size(1016, 760);
        StartPosition = FormStartPosition.CenterParent;

        CarregarClientes();
        CarregarProdutos();
        MontarTela();
        NovaVenda();

        if (vendaPendenteId > 0) CarregarPendente(vendaPendenteId);
    }

    // ---------- COMBOS ----------
    private void CarregarClientes()
    {
        cmbCliente.Items.Add(new Cliente { Id = 0, Nome = "Consumidor final" });
        cmbCliente.Items.AddRange(ListarClientes().ToArray());
        cmbCliente.SelectedIndex = 0;
    }

    private void CarregarProdutos()
    {
        cmbProduto.Items.AddRange(ListarProdutos().ToArray());
    }

    private void RecarregarProdutos()
    {
        cmbProduto.Items.Clear();
        CarregarProdutos();
        cmbProduto.SelectedIndex = -1;
        AtualizarInfoProduto();
    }

    // ---------- MONTAGEM DA TELA ----------
    private void MontarTela()
    {
        Controls.Add(Tema.Cabecalho("Nova Venda", "Monte o carrinho e finalize a venda"));
        btnNovoCliente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls.Add(btnNovoCliente);
        btnNovoCliente.BringToFront();


        // Cartão: adicionar produto
        var cardAdd = Tema.Cartao(20, 86, 960, 115);
        cardAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        cardAdd.Controls.Add(Tema.Rotulo("Cliente", 15, 12));
        cardAdd.Controls.Add(Tema.Rotulo("Produto *", 310, 12));
        cardAdd.Controls.Add(Tema.Rotulo("Qtd *", 685, 12));

        Tema.Posicionar(cmbCliente, 15, 35, 280);
        Tema.Posicionar(cmbProduto, 310, 35, 360);
        Tema.Posicionar(nudQtd, 685, 35, 90);
        lblInfoProduto.Location = new Point(310, 80);

        btnAdicionar.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        cardAdd.Controls.AddRange(new Control[] { cmbCliente, cmbProduto, nudQtd, lblInfoProduto, btnAdicionar });
        Controls.Add(cardAdd);

        // Cartão: carrinho
        var cardCarrinho = Tema.Cartao(20, 213, 960, 330);
        cardCarrinho.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        var lblCarrinho = new Label
        {
            Text = "Carrinho",
            Font = Tema.FonteNegrito,
            ForeColor = Tema.Texto,
            Location = new Point(15, 15),
            AutoSize = true
        };

        Tema.EstilizarGrid(grid);
        grid.Location = new Point(15, 50);
        grid.Size = new Size(930, 268);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        ConfigurarGrid();

        cardCarrinho.Controls.Add(lblCarrinho);
        cardCarrinho.Controls.Add(grid);
        Controls.Add(cardCarrinho);

        // Cartão: pagamento, totais e botões
        var cardTotais = Tema.Cartao(20, 555, 960, 150);
        cardTotais.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        cmbPagamento.Items.AddRange(new object[] { "Dinheiro", "Cartão de débito", "Cartão de crédito", "Pix" });

        cardTotais.Controls.Add(Tema.Rotulo("Forma de pagamento *", 15, 15));
        cardTotais.Controls.Add(Tema.Rotulo("Desconto (R$)", 250, 15));
        Tema.Posicionar(cmbPagamento, 15, 38, 220);
        Tema.Posicionar(nudDesconto, 250, 38, 130);
        lblSubtotal.Location = new Point(560, 18);
        lblTotal.Location = new Point(558, 40);

        btnFechar.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        cardTotais.Controls.AddRange(new Control[]
        {
            cmbPagamento, nudDesconto, lblSubtotal, lblTotal,
            btnFinalizar, btnSalvar, btnRemover, btnLimpar, btnFechar

        });
        Controls.Add(cardTotais);

        // Eventos
        cmbProduto.SelectedIndexChanged += (_, _) => AtualizarInfoProduto();
        btnAdicionar.Click += BtnAdicionar_Click;
        btnRemover.Click += BtnRemover_Click;
        btnLimpar.Click += BtnLimpar_Click;
        btnFinalizar.Click += BtnFinalizar_Click;
        btnFechar.Click += (_, _) => Close();
        btnSalvar.Click += BtnSalvar_Click;
        btnNovoCliente.Click += BtnNovoCliente_Click;
        nudDesconto.ValueChanged += (_, _) => { alterado = true; RecalcularTotais(); };

        // Avisa se tentar sair com itens no carrinho (também vale pro X da janela)
        FormClosing += (_, e) =>
        {
            if (alterado && carrinho.Count > 0 &&
                MessageBox.Show("Há itens não salvos no carrinho. Sair mesmo assim?", "Atenção",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                e.Cancel = true;
        };
    }
    // ---------- GRID DO CARRINHO ----------
    private void ConfigurarGrid()
    {
        grid.AutoGenerateColumns = true;
        grid.DataSource = carrinho;

        // Ajustes só se a coluna existir
        if (grid.Columns["ProdutoId"] is { } colId) colId.Visible = false;
        if (grid.Columns["ProdutoNome"] is { } colProd) colProd.HeaderText = "Produto";
        if (grid.Columns["Quantidade"] is { } colQtd)
        {
            colQtd.HeaderText = "Qtd";
            colQtd.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colQtd.Width = 80;
        }
        if (grid.Columns["PrecoUnitario"] is { } colPreco)
        {
            colPreco.HeaderText = "Preço unit.";
            colPreco.DefaultCellStyle.Format = "C2";
            colPreco.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        if (grid.Columns["Subtotal"] is { } colSub)
        {
            colSub.DefaultCellStyle.Format = "C2";
            colSub.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    // ---------- LÓGICA DO CARRINHO ----------
    private int QuantidadeNoCarrinho(int produtoId)
        => carrinho.Where(i => i.ProdutoId == produtoId).Sum(i => i.Quantidade);

    private void AtualizarInfoProduto()
    {
        if (cmbProduto.SelectedItem is Produto p)
        {
            int disponivel = p.Estoque - QuantidadeNoCarrinho(p.Id);
            lblInfoProduto.Text = $"Preço: {p.Preco:C2}   |   Disponível: {disponivel} un.";
            lblInfoProduto.ForeColor = disponivel <= 0 ? Tema.Perigo : Tema.TextoSuave;
        }
        else
        {
            lblInfoProduto.Text = "Selecione um produto";
            lblInfoProduto.ForeColor = Tema.TextoSuave;
        }
    }

    private void RecalcularTotais()
    {
        decimal subtotal = carrinho.Sum(i => i.Subtotal);

        nudDesconto.Maximum = subtotal; // desconto nunca passa do subtotal
        decimal total = subtotal - nudDesconto.Value;

        lblSubtotal.Text = $"Subtotal: {subtotal:C2}";
        lblTotal.Text = $"Total: {total:C2}";
    }

    private void NovaVenda()
    {
        vendaId = 0;
        alterado = false;
        Text = "Nova Venda";
        carrinho.Clear();
        cmbCliente.SelectedIndex = 0;
        cmbProduto.SelectedIndex = -1;
        cmbPagamento.SelectedIndex = -1;
        nudQtd.Value = 1;
        nudDesconto.Value = 0;
        RecalcularTotais();
        AtualizarInfoProduto();
    }

    // ---------- AÇÕES ----------
    private static void Aviso(string msg, Control campo)
    {
        MessageBox.Show(msg, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        campo.Focus();
    }

    private void BtnAdicionar_Click(object? sender, EventArgs e)
    {
        if (cmbProduto.SelectedItem is not Produto p)
        {
            Aviso("Selecione o produto.", cmbProduto);
            return;
        }

        int qtd = (int)nudQtd.Value;
        int noCarrinho = QuantidadeNoCarrinho(p.Id);

        if (qtd + noCarrinho > p.Estoque)
        {
            Aviso($"Estoque insuficiente. Disponível: {p.Estoque - noCarrinho} un.", nudQtd);
            return;
        }

        var existente = carrinho.FirstOrDefault(i => i.ProdutoId == p.Id);
        if (existente != null)
        {
            existente.Quantidade += qtd;
            carrinho.ResetItem(carrinho.IndexOf(existente)); // atualiza a linha no grid
        }
        else
        {
            carrinho.Add(new ItemVenda
            {
                ProdutoId = p.Id,
                ProdutoNome = p.Nome,
                Quantidade = qtd,
                PrecoUnitario = p.Preco
            });
        }

        nudQtd.Value = 1;
        cmbProduto.SelectedIndex = -1;
        RecalcularTotais();
        grid.ClearSelection();
        alterado = true;
        cmbProduto.Focus();
    }

    private void BtnRemover_Click(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0 || grid.SelectedRows[0].DataBoundItem is not ItemVenda item)
        {
            MessageBox.Show("Clique no item do carrinho que deseja remover.", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        carrinho.Remove(item);
        RecalcularTotais();
        AtualizarInfoProduto();
        alterado = true;
        grid.ClearSelection();
    }

    private void BtnLimpar_Click(object? sender, EventArgs e)
    {
        if (carrinho.Count > 0)
        {
            var resp = MessageBox.Show("Limpar o carrinho e começar de novo?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;
        }
        NovaVenda();
    }

    private void BtnFinalizar_Click(object? sender, EventArgs e)
    {
        if (carrinho.Count == 0)
        {
            Aviso("Adicione pelo menos um produto ao carrinho.", cmbProduto);
            return;
        }
        if (cmbPagamento.SelectedItem is not string pagamento)
        {
            Aviso("Selecione a forma de pagamento.", cmbPagamento);
            return;
        }

        decimal subtotal = carrinho.Sum(i => i.Subtotal);
        decimal desconto = nudDesconto.Value;
        decimal total = subtotal - desconto;

        var resp = MessageBox.Show($"Finalizar a venda no valor de {total:C2}?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (resp != DialogResult.Yes) return;

        try
        {
            var cliente = (Cliente)cmbCliente.SelectedItem!;

            var venda = new Venda
            {
                Data = DateTime.Now,
                ClienteId = cliente.Id == 0 ? null : cliente.Id,
                ClienteNome = cliente.Nome,
                FormaPagamento = pagamento,
                Subtotal = subtotal,
                Desconto = desconto,
                Total = total,
                Itens = carrinho.ToList()
            };

            vendaDao.Registrar(venda, Sessao.UsuarioId);

            if (vendaId > 0) vendaDao.ExcluirPendente(vendaId);   // a pendente vira a venda finalizada

            MessageBox.Show($"Venda #{venda.Id} registrada com sucesso!\nTotal: {venda.Total:C2}", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            NovaVenda();
            RecarregarProdutos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);  // sem o prefixo, o DAO já coloca
        }
    }

    private void BtnNovoCliente_Click(object? sender, EventArgs e)
    {
        // TODO: trocar por um formulário de cadastro rápido (ex.: new FrmClienteCadastro().ShowDialog())
        new FrmClientes().ShowDialog();
        RecarregarClientes();
    }

    private void RecarregarClientes()
    {
        int idAtual = (cmbCliente.SelectedItem as Cliente)?.Id ?? 0;
        cmbCliente.Items.Clear();
        CarregarClientes();   // deixa "Consumidor final" selecionado
        foreach (var item in cmbCliente.Items)
            if (item is Cliente c && c.Id == idAtual) { cmbCliente.SelectedItem = item; break; }
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (carrinho.Count == 0)
        {
            Aviso("Adicione pelo menos um produto ao carrinho.", cmbProduto);
            return;
        }

        try
        {
            decimal subtotal = carrinho.Sum(i => i.Subtotal);
            var cliente = (Cliente)cmbCliente.SelectedItem!;

            var venda = new Venda
            {
                Id = vendaId,                                   // 0 = cria, >0 = atualiza a pendente
                Data = DateTime.Now,
                ClienteId = cliente.Id == 0 ? null : cliente.Id,
                ClienteNome = cliente.Nome,
                FormaPagamento = cmbPagamento.SelectedItem as string,   // pode ser nulo
                Subtotal = subtotal,
                Desconto = nudDesconto.Value,
                Total = subtotal - nudDesconto.Value,
                Status = "Pendente",
                Itens = carrinho.ToList()
            };

            vendaId = vendaDao.SalvarPendente(venda, Sessao.UsuarioId);
            alterado = false;

            MessageBox.Show($"Venda #{vendaId} salva como pendente.", "Salva",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();   // não pergunta nada, pois alterado = false
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CarregarPendente(int id)
    {
        var v = vendaDao.Carregar(id);
        if (v == null || v.Status != "Pendente")
        {
            MessageBox.Show("Venda pendente não encontrada.", "Aviso");
            return;
        }

        vendaId = v.Id;
        Text = $"Venda #{v.Id} (pendente)";

        foreach (var item in cmbCliente.Items)
            if (item is Cliente c && c.Id == (v.ClienteId ?? 0)) { cmbCliente.SelectedItem = item; break; }

        foreach (var i in v.Itens) carrinho.Add(i);
        if (v.FormaPagamento != null) cmbPagamento.SelectedItem = v.FormaPagamento;

        RecalcularTotais();                 // ajusta o Maximum do desconto antes de preencher
        nudDesconto.Value = Math.Min(v.Desconto, nudDesconto.Maximum);
        AtualizarInfoProduto();
        alterado = false;
    }

    private static List<Cliente> ListarClientes()
    => new ClienteDAO(ConexaoMySQL.ConnectionString).ListarClientes();

    private static List<Produto> ListarProdutos()
        => new ProdutoDAO(ConexaoMySQL.ConnectionString).Listar("", 0);
}