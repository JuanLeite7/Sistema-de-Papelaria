using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Util;

namespace Papelaria.Forms;

public class FrmDashboard : UserControl
{
    private readonly FlowLayoutPanel painelIndicadores;
    private readonly Label lblAtualizacao;
    private readonly Label lblErro;
    private readonly DashboardDAO dashboardDao = new();

    public FrmDashboard()
    {
        Dock = DockStyle.Fill;
        BackColor = Tema.Fundo;
        Padding = new Padding(24);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Fundo,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0),
            AutoScroll = true
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Cabeçalho
        var cabecalho = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Fundo
        };

        var lblTitulo = new Label
        {
            Text = "Visão geral",
            Font = new Font("Segoe UI", 21F, FontStyle.Bold),
            ForeColor = Tema.Texto,
            Location = new Point(0, 0),
            AutoSize = true
        };

        var lblSubtitulo = new Label
        {
            Text = "Acompanhe os principais números da sua papelaria.",
            Font = Tema.Fonte,
            ForeColor = Tema.TextoSuave,
            Location = new Point(2, 43),
            AutoSize = true
        };

        var btnAtualizar = Tema.Botao("↻  Atualizar", Tema.Primaria, 0, 0, 125, 38);
        btnAtualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAtualizar.Location = new Point(Width - btnAtualizar.Width, 12);
        btnAtualizar.Click += (_, _) => CarregarDados();

        cabecalho.Resize += (_, _) =>
            btnAtualizar.Location = new Point(
                cabecalho.ClientSize.Width - btnAtualizar.Width, 12);

        lblAtualizacao = new Label
        {
            Text = "Atualizando...",
            Font = Tema.FontePequena,
            ForeColor = Tema.TextoSuave,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        cabecalho.Controls.Add(lblTitulo);
        cabecalho.Controls.Add(lblSubtitulo);
        cabecalho.Controls.Add(btnAtualizar);
        cabecalho.Controls.Add(lblAtualizacao);

        cabecalho.Resize += (_, _) =>
            lblAtualizacao.Location = new Point(
                Math.Max(0, cabecalho.ClientSize.Width - 125), 54);

        // Cartões
        painelIndicadores = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Fundo,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            AutoScroll = true,
            Padding = new Padding(0, 8, 0, 8),
            Margin = new Padding(0)
        };

        // Conteúdo inferior
        var inferior = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Fundo,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0, 10, 0, 0)
        };

        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        inferior.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var painelGrafico = CriarCartaoConteudo("Faturamento dos últimos 7 dias");
        var grafico = new GraficoFaturamento
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(14, 0, 14, 12)
        };
        painelGrafico.Controls.Add(grafico);

        var painelDireito = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Fundo,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(12, 0, 0, 0)
        };
        painelDireito.RowStyles.Add(new RowStyle(SizeType.Percent, 68));
        painelDireito.RowStyles.Add(new RowStyle(SizeType.Percent, 32));

        var painelVendas = CriarCartaoConteudo("Últimas vendas");
        var grade = CriarGradeVendas();
        painelVendas.Controls.Add(grade);

        var painelAviso = CriarCartaoConteudo("Atenção ao estoque");
        lblErro = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Carregando informações...",
            Font = Tema.Fonte,
            ForeColor = Tema.TextoSuave,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 12, 8)
        };
        painelAviso.Controls.Add(lblErro);

        painelDireito.Controls.Add(painelVendas, 0, 0);
        painelDireito.Controls.Add(painelAviso, 0, 1);

        inferior.Controls.Add(painelGrafico, 0, 0);
        inferior.Controls.Add(painelDireito, 1, 0);

        layout.Controls.Add(cabecalho, 0, 0);
        layout.Controls.Add(painelIndicadores, 0, 1);
        layout.Controls.Add(inferior, 0, 2);

        Controls.Add(layout);

        // O gráfico e a grade são atualizados no método CarregarDados.
        CarregarDados();
    }

    private void CarregarDados()
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            DashboardDados dados = dashboardDao.ObterDados();

            painelIndicadores.Controls.Clear();
            painelIndicadores.Controls.Add(CriarIndicador(
                "Produtos ativos", dados.ProdutosAtivos.ToString("N0"), "PRODUTOS", Tema.Primaria));
            painelIndicadores.Controls.Add(CriarIndicador(
                "Vendas hoje", dados.VendasHoje.ToString("N0"), "VENDAS", Tema.Sucesso));
            painelIndicadores.Controls.Add(CriarIndicador(
                "Faturamento hoje", dados.FaturamentoHoje.ToString("C2"), "FATURAMENTO", Tema.Primaria));
            painelIndicadores.Controls.Add(CriarIndicador(
                "Estoque baixo", dados.EstoqueBaixo.ToString("N0"), "REPOSIÇÃO", Tema.Alerta));
            painelIndicadores.Controls.Add(CriarIndicador(
                "Clientes", dados.ClientesCadastrados.ToString("N0"), "CADASTROS", Tema.Neutro));

            var grafico = Controls.Find("graficoFaturamento", true)
                .OfType<GraficoFaturamento>()
                .FirstOrDefault();

            // O gráfico pode estar dentro do layout; busca recursiva pelo nome.
            grafico ??= LocalizarGrafico(this);
            grafico?.Atualizar(dados.VendasUltimosSeteDias);

            var grade = LocalizarGrade(this);
            if (grade != null)
            {
                grade.DataSource = null;
                grade.DataSource = dados.UltimasVendas;
            }

            lblErro.Text = dados.EstoqueBaixo == 0
                ? "✓  Nenhum produto está no limite de estoque."
                : $"⚠  Existem {dados.EstoqueBaixo} produto(s) no limite ou abaixo do estoque mínimo.\n\nConsulte a tela de Estoque para verificar os itens.";

            lblErro.ForeColor = dados.EstoqueBaixo == 0
                ? Tema.Sucesso
                : Tema.Alerta;

            lblAtualizacao.Text = "Atualizado às " + DateTime.Now.ToString("HH:mm");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Não foi possível carregar os dados do dashboard.\n\n" + ex.Message,
                "Dashboard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            lblAtualizacao.Text = "Falha na atualização";
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private static Panel CriarIndicador(
        string titulo, string valor, string detalhe, Color cor)
    {
        var card = new Panel
        {
            Width = 220,
            Height = 112,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 14, 8)
        };

        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Tema.Borda);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var faixa = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = cor
        };

        var lblTitulo = new Label
        {
            Text = titulo,
            Location = new Point(18, 15),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Tema.TextoSuave
        };

        var lblValor = new Label
        {
            Text = valor,
            Location = new Point(17, 39),
            AutoSize = true,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = Tema.Texto
        };

        var lblDetalhe = new Label
        {
            Text = detalhe,
            Location = new Point(19, 82),
            AutoSize = true,
            Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
            ForeColor = cor
        };

        card.Controls.Add(lblTitulo);
        card.Controls.Add(lblValor);
        card.Controls.Add(lblDetalhe);
        card.Controls.Add(faixa);

        return card;
    }

    private static Panel CriarCartaoConteudo(string titulo)
    {
        var painel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(14)
        };

        painel.Paint += (_, e) =>
        {
            using var pen = new Pen(Tema.Borda);
            e.Graphics.DrawRectangle(pen, 0, 0, painel.Width - 1, painel.Height - 1);
        };

        var lblTitulo = new Label
        {
            Text = titulo,
            Dock = DockStyle.Top,
            Height = 42,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Tema.Texto,
            Padding = new Padding(2, 8, 0, 0)
        };

        painel.Controls.Add(lblTitulo);
        return painel;
    }

    private static DataGridView CriarGradeVendas()
    {
        var grade = new DataGridView
        {
            Name = "gradeUltimasVendas",
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        Tema.EstilizarGrid(grade);

        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Nº",
            DataPropertyName = nameof(VendaDashboard.IdVenda),
            FillWeight = 35
        });

        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Cliente",
            DataPropertyName = nameof(VendaDashboard.Cliente),
            FillWeight = 95
        });

        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Valor",
            DataPropertyName = nameof(VendaDashboard.ValorTotal),
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
        });

        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Data",
            DataPropertyName = nameof(VendaDashboard.DataVenda),
            FillWeight = 75,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM HH:mm" }
        });

        return grade;
    }

    private static GraficoFaturamento? LocalizarGrafico(Control pai)
    {
        foreach (Control controle in pai.Controls)
        {
            if (controle is GraficoFaturamento grafico)
                return grafico;

            var encontrado = LocalizarGrafico(controle);
            if (encontrado != null)
                return encontrado;
        }

        return null;
    }

    private static DataGridView? LocalizarGrade(Control pai)
    {
        foreach (Control controle in pai.Controls)
        {
            if (controle is DataGridView grade &&
                grade.Name == "gradeUltimasVendas")
                return grade;

            var encontrado = LocalizarGrade(controle);
            if (encontrado != null)
                return encontrado;
        }

        return null;
    }

    private sealed class GraficoFaturamento : Panel
    {
        private List<PontoGraficoDashboard> pontos = new();

        public GraficoFaturamento()
        {
            Name = "graficoFaturamento";
            BackColor = Color.White;
            DoubleBuffered = true;
        }

        public void Atualizar(List<PontoGraficoDashboard> novosPontos)
        {
            pontos = novosPontos ?? new List<PontoGraficoDashboard>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int esquerda = 66;
            int direita = Width - 20;
            int topo = 18;
            int baseY = Height - 42;

            if (direita <= esquerda || baseY <= topo)
                return;

            using var fonte = new Font("Segoe UI", 8F);
            using var pincelTexto = new SolidBrush(Tema.TextoSuave);
            using var pincelGrade = new Pen(Tema.Borda);
            using var pincelLinha = new Pen(Tema.Primaria, 3F)
            {
                LineJoin = LineJoin.Round,
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            using var pincelPonto = new SolidBrush(Tema.Primaria);
            using var pincelArea = new SolidBrush(Color.FromArgb(35, Tema.Primaria));

            decimal maior = pontos.Count == 0 ? 0 : pontos.Max(p => p.Faturamento);
            if (maior <= 0)
                maior = 1;

            for (int i = 0; i <= 4; i++)
            {
                int y = baseY - (baseY - topo) * i / 4;
                g.DrawLine(pincelGrade, esquerda, y, direita, y);

                decimal valor = maior * i / 4;
                g.DrawString(valor.ToString("C0"), fonte, pincelTexto, 0, y - 8);
            }

            if (pontos.Count == 0)
                return;

            var coordenadas = new List<PointF>();

            for (int i = 0; i < pontos.Count; i++)
            {
                float x = esquerda + (direita - esquerda) *
                    i / Math.Max(1, pontos.Count - 1);

                float y = baseY - (float)(pontos[i].Faturamento / maior) *
                    (baseY - topo);

                coordenadas.Add(new PointF(x, y));

                g.DrawString(
                    pontos[i].Data.ToString("dd/MM"),
                    fonte,
                    pincelTexto,
                    x - 17,
                    baseY + 12);
            }

            if (coordenadas.Count > 1)
            {
                var area = new List<PointF>(coordenadas)
                {
                    new PointF(coordenadas[^1].X, baseY),
                    new PointF(coordenadas[0].X, baseY)
                };

                g.FillPolygon(pincelArea, area.ToArray());
                g.DrawLines(pincelLinha, coordenadas.ToArray());
            }

            foreach (PointF ponto in coordenadas)
                g.FillEllipse(
                    pincelPonto,
                    ponto.X - 4,
                    ponto.Y - 4,
                    8,
                    8);
        }
    }
}
