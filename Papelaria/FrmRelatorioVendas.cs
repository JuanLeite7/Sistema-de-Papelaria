using System.Text;
using Papelaria.Model;
using Papelaria.Util;
using Papelaria.Conexao;
using Papelaria.DAO;

namespace Papelaria.Forms;

public class FrmRelatorioVendas : Form
{
    private readonly CheckBox chkTodoPeriodo = new()
    {
        Text = "Todo o período",
        Checked = true,
        AutoSize = true
    };

    private readonly DateTimePicker dtInicio = new()
    {
        Format = DateTimePickerFormat.Short,
        Enabled = false
    };

    private readonly DateTimePicker dtFim = new()
    {
        Format = DateTimePickerFormat.Short,
        Enabled = false
    };

    private readonly ComboBox cmbPagamento = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly Panel cardQtd =
        Tema.CartaoIndicador("Vendas realizadas", "0", Tema.Primaria);

    private readonly Panel cardFaturamento =
        Tema.CartaoIndicador("Faturamento", "R$ 0,00", Tema.Sucesso);

    private readonly Panel cardTicket =
        Tema.CartaoIndicador("Ticket médio", "R$ 0,00", Tema.Alerta);

    private readonly Panel cardDescontos =
        Tema.CartaoIndicador("Descontos concedidos", "R$ 0,00", Tema.Perigo);

    private readonly DataGridView gridPagamento = new();
    private readonly DataGridView gridProdutos = new();

    private readonly Button btnExportar =
        Tema.Botao("Exportar Excel", Tema.Primaria, 710, 668, 140, 42);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 860, 668, 120, 42);

    private readonly VendaDAO vendaDao =
        new(ConexaoMySQL.ConnectionString);

    private List<Venda> vendasRelatorio = new();
    private List<LinhaPagamento> pagamentosRelatorio = new();
    private List<LinhaProduto> produtosRelatorio = new();

    public FrmRelatorioVendas()
    {
        Text = "Relatório de Vendas";
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(1000, 720);
        MinimumSize = new Size(1016, 760);
        StartPosition = FormStartPosition.CenterParent;

        ConfigurarGrids();
        MontarTela();
        CarregarRelatorio();
    }

    private void ConfigurarGrids()
    {
        gridPagamento.AutoGenerateColumns = false;
        gridPagamento.Columns.Clear();

        gridPagamento.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "FormaPagamento",
            DataPropertyName = "FormaPagamento",
            HeaderText = "Pagamento",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        gridPagamento.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Vendas",
            DataPropertyName = "Vendas",
            HeaderText = "Vendas",
            Width = 65,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        });

        gridPagamento.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Total",
            DataPropertyName = "Total",
            HeaderText = "Total",
            Width = 115,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "C2"
            }
        });

        gridPagamento.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Participacao",
            DataPropertyName = "Participacao",
            HeaderText = "%",
            Width = 65,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "P1"
            }
        });

        gridProdutos.AutoGenerateColumns = false;
        gridProdutos.Columns.Clear();

        gridProdutos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Produto",
            DataPropertyName = "Produto",
            HeaderText = "Produto",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        gridProdutos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "QuantidadeVendida",
            DataPropertyName = "QuantidadeVendida",
            HeaderText = "Qtd. vendida",
            Width = 110,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        });

        gridProdutos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Faturamento",
            DataPropertyName = "Faturamento",
            HeaderText = "Valor bruto",
            Width = 125,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "C2"
            }
        });

        Tema.EstilizarGrid(gridPagamento);
        Tema.EstilizarGrid(gridProdutos);

        gridPagamento.ReadOnly = true;
        gridProdutos.ReadOnly = true;

        gridPagamento.AllowUserToAddRows = false;
        gridProdutos.AllowUserToAddRows = false;

        gridPagamento.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        gridProdutos.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        gridPagamento.MultiSelect = false;
        gridProdutos.MultiSelect = false;
    }

    private void MontarTela()
    {
        Controls.Add(
            Tema.Cabecalho(
                "Relatório de Vendas",
                "Resumo do faturamento por período"
            )
        );

        var cardFiltros = Tema.Cartao(20, 86, 960, 72);

        cardFiltros.Anchor =
            AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        DateTime hoje = DateTime.Today;

        dtInicio.Value =
            new DateTime(hoje.Year, hoje.Month, 1);

        dtFim.Value = hoje;

        cmbPagamento.Items.Add("Todas as formas");

        cmbPagamento.Items.AddRange(new object[]
        {
            "Dinheiro",
            "Cartão de débito",
            "Cartão de crédito",
            "Pix"
        });

        cmbPagamento.SelectedIndex = 0;

        cardFiltros.Controls.Add(
            Tema.Rotulo("Período", 15, 8)
        );

        cardFiltros.Controls.Add(
            Tema.Rotulo("até", 307, 40)
        );

        cardFiltros.Controls.Add(
            Tema.Rotulo("Forma de pagamento", 660, 8)
        );

        chkTodoPeriodo.Font = Tema.Fonte;
        chkTodoPeriodo.Location = new Point(15, 34);

        Tema.Posicionar(dtInicio, 170, 32, 120);
        Tema.Posicionar(dtFim, 340, 32, 120);
        Tema.Posicionar(cmbPagamento, 660, 32, 285);

        cardFiltros.Controls.AddRange(new Control[]
        {
            chkTodoPeriodo,
            dtInicio,
            dtFim,
            cmbPagamento
        });

        Controls.Add(cardFiltros);

        Control[] indicadores =
        {
            cardQtd,
            cardFaturamento,
            cardTicket,
            cardDescontos
        };

        for (int i = 0; i < indicadores.Length; i++)
        {
            indicadores[i].Size = new Size(225, 100);

            indicadores[i].Location =
                new Point(20 + i * 245, 170);

            indicadores[i].Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            Controls.Add(indicadores[i]);
        }

        var cardPag = Tema.Cartao(20, 282, 400, 370);

        cardPag.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Bottom;

        var lblPag = new Label
        {
            Text = "Vendas por forma de pagamento",
            Font = Tema.FonteNegrito,
            ForeColor = Tema.Texto,
            Location = new Point(15, 15),
            AutoSize = true
        };

        gridPagamento.Location = new Point(15, 50);
        gridPagamento.Size = new Size(370, 305);

        gridPagamento.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardPag.Controls.Add(lblPag);
        cardPag.Controls.Add(gridPagamento);

        Controls.Add(cardPag);

        var cardProd = Tema.Cartao(435, 282, 545, 370);

        cardProd.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        var lblProd = new Label
        {
            Text = "Produtos mais vendidos",
            Font = Tema.FonteNegrito,
            ForeColor = Tema.Texto,
            Location = new Point(15, 15),
            AutoSize = true
        };

        gridProdutos.Location = new Point(15, 50);
        gridProdutos.Size = new Size(515, 305);

        gridProdutos.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardProd.Controls.Add(lblProd);
        cardProd.Controls.Add(gridProdutos);

        Controls.Add(cardProd);

        btnExportar.Anchor =
            AnchorStyles.Bottom | AnchorStyles.Right;

        btnFechar.Anchor =
            AnchorStyles.Bottom | AnchorStyles.Right;

        Controls.Add(btnExportar);
        Controls.Add(btnFechar);

        chkTodoPeriodo.CheckedChanged += (_, _) =>
        {
            dtInicio.Enabled = dtFim.Enabled =
                !chkTodoPeriodo.Checked;

            CarregarRelatorio();
        };

        dtInicio.ValueChanged += (_, _) =>
            CarregarRelatorio();

        dtFim.ValueChanged += (_, _) =>
            CarregarRelatorio();

        cmbPagamento.SelectedIndexChanged += (_, _) =>
            CarregarRelatorio();

        btnExportar.Click += (_, _) =>
            ExportarRelatorio();

        btnFechar.Click += (_, _) =>
            Close();
    }

    private void CarregarRelatorio()
    {
        try
        {
            if (!chkTodoPeriodo.Checked &&
                dtInicio.Value.Date > dtFim.Value.Date)
            {
                btnExportar.Enabled = false;

                MessageBox.Show(
                    "A data inicial não pode ser maior que a data final.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DateTime? inicio =
                chkTodoPeriodo.Checked
                    ? null
                    : dtInicio.Value.Date;

            DateTime? fim =
                chkTodoPeriodo.Checked
                    ? null
                    : dtFim.Value.Date;

            string? pagamento =
                cmbPagamento.SelectedIndex <= 0
                    ? null
                    : cmbPagamento.SelectedItem?.ToString();

            List<Venda> vendas =
                vendaDao.Listar("", inicio, fim);

            if (!string.IsNullOrWhiteSpace(pagamento))
            {
                vendas = vendas
                    .Where(v => string.Equals(
                        v.FormaPagamento,
                        pagamento,
                        StringComparison.OrdinalIgnoreCase
                    ))
                    .ToList();
            }

            vendasRelatorio = vendas;

            decimal faturamento =
                vendas.Sum(v => v.Total);

            decimal descontos =
                vendas.Sum(v => v.Desconto);

            decimal ticket =
                vendas.Count == 0
                    ? 0
                    : faturamento / vendas.Count;

            DefinirValor(
                cardQtd,
                vendas.Count.ToString()
            );

            DefinirValor(
                cardFaturamento,
                faturamento.ToString("C2")
            );

            DefinirValor(
                cardTicket,
                ticket.ToString("C2")
            );

            DefinirValor(
                cardDescontos,
                descontos.ToString("C2")
            );

            pagamentosRelatorio = vendas
                .GroupBy(v =>
                    string.IsNullOrWhiteSpace(v.FormaPagamento)
                        ? "Não informado"
                        : v.FormaPagamento!
                )
                .Select(g => new LinhaPagamento
                {
                    FormaPagamento = g.Key,
                    Vendas = g.Count(),
                    Total = g.Sum(v => v.Total),

                    Participacao =
                        faturamento == 0
                            ? 0
                            : g.Sum(v => v.Total) / faturamento
                })
                .OrderByDescending(p => p.Total)
                .ToList();

            gridPagamento.DataSource = null;
            gridPagamento.DataSource = pagamentosRelatorio;
            gridPagamento.ClearSelection();

            produtosRelatorio = vendas
                .SelectMany(v => v.Itens ?? new List<ItemVenda>())
                .GroupBy(i => i.ProdutoNome)
                .Select(g => new LinhaProduto
                {
                    Produto = g.Key,
                    QuantidadeVendida =
                        g.Sum(i => i.Quantidade),

                    Faturamento =
                        g.Sum(i => i.Subtotal)
                })
                .OrderByDescending(p => p.QuantidadeVendida)
                .Take(10)
                .ToList();

            gridProdutos.DataSource = null;
            gridProdutos.DataSource = produtosRelatorio;
            gridProdutos.ClearSelection();

            btnExportar.Enabled = vendas.Count > 0;
        }
        catch (Exception ex)
        {
            btnExportar.Enabled = false;

            MessageBox.Show(
                "Erro ao gerar o relatório: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private static void DefinirValor(Panel card, string texto)
    {
        if (card.Controls["valor"] is Label lbl)
        {
            lbl.Text = texto;
            return;
        }

        Label? labelValor = card.Controls
            .OfType<Label>()
            .FirstOrDefault(l =>
                l.Name.Equals(
                    "valor",
                    StringComparison.OrdinalIgnoreCase
                )
            );

        if (labelValor != null)
            labelValor.Text = texto;
    }

    private void ExportarRelatorio()
    {
        if (vendasRelatorio.Count == 0)
        {
            MessageBox.Show(
                "Não existem vendas para exportar.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        using SaveFileDialog salvar = new()
        {
            Title = "Exportar relatório de vendas",
            Filter = "Arquivo CSV (*.csv)|*.csv",
            FileName =
                $"Relatorio_Vendas_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            DefaultExt = "csv",
            AddExtension = true
        };

        if (salvar.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            StringBuilder csv = new();

            csv.AppendLine("RELATÓRIO DE VENDAS");
            csv.AppendLine();

            csv.AppendLine(
                $"Vendas realizadas;{vendasRelatorio.Count}"
            );

            csv.AppendLine(
                $"Faturamento;{vendasRelatorio.Sum(v => v.Total):C2}"
            );

            csv.AppendLine(
                $"Ticket médio;{(vendasRelatorio.Count == 0 ? 0 : vendasRelatorio.Sum(v => v.Total) / vendasRelatorio.Count):C2}"
            );

            csv.AppendLine(
                $"Descontos concedidos;{vendasRelatorio.Sum(v => v.Desconto):C2}"
            );

            csv.AppendLine();

            csv.AppendLine("VENDAS POR FORMA DE PAGAMENTO");

            csv.AppendLine(
                "Pagamento;Quantidade de vendas;Total;Participação"
            );

            foreach (LinhaPagamento item in pagamentosRelatorio)
            {
                csv.AppendLine(
                    $"{EscaparCsv(item.FormaPagamento)};" +
                    $"{item.Vendas};" +
                    $"{item.Total:C2};" +
                    $"{item.Participacao:P1}"
                );
            }

            csv.AppendLine();
            csv.AppendLine("PRODUTOS MAIS VENDIDOS");

            csv.AppendLine(
                "Produto;Quantidade vendida;Valor bruto"
            );

            foreach (LinhaProduto item in produtosRelatorio)
            {
                csv.AppendLine(
                    $"{EscaparCsv(item.Produto)};" +
                    $"{item.QuantidadeVendida};" +
                    $"{item.Faturamento:C2}"
                );
            }

            File.WriteAllText(
                salvar.FileName,
                csv.ToString(),
                new UTF8Encoding(true)
            );

            MessageBox.Show(
                "Relatório exportado com sucesso! O arquivo CSV pode ser aberto no Microsoft Excel.",
                "Exportação concluída",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao exportar o relatório: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private static string EscaparCsv(string? texto)
    {
        texto ??= "";

        return "\"" +
            texto.Replace("\"", "\"\"") +
            "\"";
    }

    private sealed class LinhaPagamento
    {
        public string FormaPagamento { get; set; } = "";
        public int Vendas { get; set; }
        public decimal Total { get; set; }
        public decimal Participacao { get; set; }
    }

    private sealed class LinhaProduto
    {
        public string Produto { get; set; } = "";
        public int QuantidadeVendida { get; set; }
        public decimal Faturamento { get; set; }
    }
}