using Papelaria.Conexao;
using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Util;
using System.ComponentModel;
using static Papelaria.Model.VendaResumo;

namespace Papelaria.Forms;

/// <summary>
/// Lista de todas as vendas com filtros de período, status e forma de pagamento.
/// Fica embaixo dos botões na página "Venda" do FrmPrincipal.
/// </summary>
public class PainelVendas : Panel
{
    private readonly VendaDAO dao = new(ConexaoMySQL.ConnectionString);

    private readonly DateTimePicker dtDe = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker dtAte = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cmbPagamento = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button btnFiltrar = Tema.Botao("Filtrar", Tema.Primaria, 0, 0, 100, 30);
    private readonly Button btnLimpar = Tema.Botao("Limpar", Tema.Neutro, 0, 0, 100, 30);
    private readonly Button btnContinuar = Tema.Botao("Continuar venda", Tema.Alerta, 0, 0, 150, 30);

    private readonly DataGridView grid = new();
    private readonly BindingList<VendaResumo> linhas = new();
    private readonly Label lblResumo = new()
    {
        Dock = DockStyle.Bottom,
        Height = 32,
        ForeColor = Tema.TextoSuave,
        TextAlign = ContentAlignment.MiddleLeft
    };

    public PainelVendas()
    {
        Dock = DockStyle.Fill;
        BackColor = Tema.Fundo;
        Padding = new Padding(24, 0, 24, 8);

        cmbStatus.Items.AddRange(new object[] { "Todos", "Finalizada", "Pendente", "Cancelada" });
        cmbPagamento.Items.AddRange(new object[] { "Todas", "Dinheiro", "Cartão de débito", "Cartão de crédito", "Pix" });

        // ----- barra de filtros -----
        var filtros = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Tema.Fundo };

        filtros.Controls.Add(Tema.Rotulo("De", 0, 6));
        filtros.Controls.Add(Tema.Rotulo("Até", 130, 6));
        filtros.Controls.Add(Tema.Rotulo("Status", 260, 6));
        filtros.Controls.Add(Tema.Rotulo("Forma de pagamento", 400, 6));
        Tema.Posicionar(dtDe, 0, 30, 120);
        Tema.Posicionar(dtAte, 130, 30, 120);
        Tema.Posicionar(cmbStatus, 260, 30, 130);
        Tema.Posicionar(cmbPagamento, 400, 30, 180);
        btnFiltrar.Location = new Point(600, 28);
        btnLimpar.Location = new Point(710, 28);
        btnContinuar.Location = new Point(820, 28);
        filtros.Controls.AddRange(new Control[]
        {
            dtDe, dtAte, cmbStatus, cmbPagamento, btnFiltrar, btnLimpar, btnContinuar
        });

        // ----- grid -----
        Tema.EstilizarGrid(grid);
        grid.Dock = DockStyle.Fill;
        grid.DataSource = linhas;
        grid.DataBindingComplete += (_, _) => AjustarColunas();
        grid.CellFormatting += Grid_CellFormatting;
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ContinuarSelecionada(); };

        // Dock: Fill primeiro, depois Bottom, Top por último
        Controls.Add(grid);
        Controls.Add(lblResumo);
        Controls.Add(filtros);

        btnFiltrar.Click += (_, _) => Carregar();
        btnLimpar.Click += (_, _) => { LimparFiltros(); Carregar(); };
        btnContinuar.Click += (_, _) => ContinuarSelecionada();

        LimparFiltros();
        Carregar();
    }

    private void LimparFiltros()
    {
        var hoje = DateTime.Today;
        dtDe.Value = new DateTime(hoje.Year, hoje.Month, 1);   // início do mês
        dtAte.Value = hoje;
        cmbStatus.SelectedIndex = 0;
        cmbPagamento.SelectedIndex = 0;
    }


    public void Carregar()
    {
        try
        {
            var filtro = new FiltroListaVendas(
     dtDe.Value.Date,
     dtAte.Value.Date,
     cmbStatus.SelectedIndex <= 0 ? null : (string)cmbStatus.SelectedItem!,
     cmbPagamento.SelectedIndex <= 0 ? null : (string)cmbPagamento.SelectedItem!);

            var vendas = dao.Listar(filtro);

            linhas.RaiseListChangedEvents = false;
            linhas.Clear();
            foreach (var v in vendas) linhas.Add(v);
            linhas.RaiseListChangedEvents = true;
            linhas.ResetBindings();

            // Cancelada não entra no faturamento
            decimal faturado = vendas.Where(v => v.Status == "CONCLUIDA").Sum(v => v.Total);
            decimal pendente = vendas.Where(v => v.Status == "Pendente").Sum(v => v.Total);
            lblResumo.Text = $"{vendas.Count} venda(s)   |   Finalizadas: {faturado:C2}   |   Pendentes: {pendente:C2}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AjustarColunas()
    {
        void Col(string nome, string titulo, int largura, string? formato = null,
                 DataGridViewContentAlignment? alinh = null)
        {
            if (grid.Columns[nome] is not { } c) return;
            c.HeaderText = titulo;
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            c.Width = largura;
            if (formato != null) c.DefaultCellStyle.Format = formato;
            if (alinh != null) c.DefaultCellStyle.Alignment = alinh.Value;
        }

        Col("Id", "Nº", 70);
        Col("Data", "Data", 150, "dd/MM/yyyy HH:mm");
        Col("FormaPagamento", "Pagamento", 160);
        Col("Total", "Total", 120, "C2", DataGridViewContentAlignment.MiddleRight);
        Col("Status", "Status", 110);

        if (grid.Columns["ClienteNome"] is { } cli)
        {
            cli.HeaderText = "Cliente";
            cli.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Status") return;

        e.CellStyle!.ForeColor = e.Value?.ToString() switch
        {
            "Finalizada" => Tema.Sucesso,
            "Pendente" => Tema.Alerta,
            "Cancelada" => Tema.Perigo,
            _ => e.CellStyle.ForeColor
        };
        e.CellStyle.Font = Tema.FonteNegrito;
    }

    private void ContinuarSelecionada()
    {
        if (grid.CurrentRow?.DataBoundItem is not VendaResumo v)
        {
            MessageBox.Show("Selecione uma venda na lista.", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (v.Status != "Pendente")
        {
            // TODO: abrir tela de detalhes da venda (itens, pagamento, devolução)
            MessageBox.Show("Só vendas pendentes podem ser continuadas.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        new FrmNovaVenda(v.Id).ShowDialog();
        Carregar();   // atualiza a lista depois de fechar
    }
}