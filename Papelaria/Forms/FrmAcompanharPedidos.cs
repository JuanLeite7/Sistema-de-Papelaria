
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Conexao;

namespace Papelaria.Forms
{
    public class FrmAcompanharPedidos : Form
    {
        private readonly PedidoCompraDAO pedidoDAO;
        private readonly FornecedorDAO fornecedorDAO;
        private readonly ProdutoDAO produtoDAO;

        private readonly ComboBox cmbStatus = new();

        private readonly DataGridView gridPedidos = new();
        private readonly DataGridView gridItens = new();

        private Label lblTotalPedidos = new();
        private Label lblPendentes = new();
        private Label lblRecebidos = new(); private readonly Label lblDetalhes = new();

        private readonly Button btnReceber = new();
        private readonly Button btnAtualizar = new();

        private readonly Dictionary<int, string> fornecedores = new();
        private readonly Dictionary<int, string> produtos = new();

        private List<PedidoCompra> pedidos = new();

        public FrmAcompanharPedidos()
        {
            pedidoDAO = new PedidoCompraDAO(
                ConexaoMySQL.ConnectionString);

            fornecedorDAO = new FornecedorDAO(
                ConexaoMySQL.ConnectionString);

            produtoDAO = new ProdutoDAO(
                ConexaoMySQL.ConnectionString);

            Text = "Acompanhar Pedidos";
            ClientSize = new Size(1050, 760);
            MinimumSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 246, 250);
            Font = new Font("Segoe UI", 10F);

            MontarTela();

            cmbStatus.SelectedIndexChanged +=
                (_, _) => AtualizarGrid();

            gridPedidos.SelectionChanged +=
                (_, _) => MostrarItensSelecionados();

            btnReceber.Click += BtnReceber_Click;

            btnAtualizar.Click +=
                (_, _) => CarregarPedidos();

            CarregarPedidos();
        }

        // ==========================================
        // MONTAGEM DA TELA
        // ==========================================

        private void MontarTela()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 8,
                Padding = new Padding(0),
                BackColor = BackColor
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 220));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            Controls.Add(layout);

            // Cabeçalho

            var cabecalho = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(79, 70, 229)
            };

            cabecalho.Controls.Add(new Label
            {
                Text = "Acompanhar Pedidos",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 17),
                AutoSize = true
            });

            cabecalho.Controls.Add(new Label
            {
                Text = "Consulte os pedidos e registre o recebimento das mercadorias.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(224, 231, 255),
                Location = new Point(28, 62),
                AutoSize = true
            });

            layout.Controls.Add(cabecalho, 0, 0);

            // Indicadores

            var painelIndicadores = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 12, 0, 0),
                BackColor = BackColor,
                WrapContents = false
            };

            lblTotalPedidos = CriarIndicador(
                painelIndicadores,
                "Total de pedidos",
                Color.FromArgb(79, 70, 229));

            lblPendentes = CriarIndicador(
                painelIndicadores,
                "Pendentes",
                Color.FromArgb(217, 119, 6));

            lblRecebidos = CriarIndicador(
                painelIndicadores,
                "Recebidos",
                Color.FromArgb(16, 185, 129));

            layout.Controls.Add(painelIndicadores, 0, 1);

            // Filtro

            var painelFiltro = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BackColor
            };

            painelFiltro.Controls.Add(new Label
            {
                Text = "Filtrar por status:",
                AutoSize = true,
                Location = new Point(22, 18),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });

            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbStatus.Items.AddRange(new object[]
            {
                "Todos",
                "PENDENTE",
                "RECEBIDO",
                "CANCELADO"
            });

            cmbStatus.SelectedIndex = 0;
            cmbStatus.Location = new Point(155, 12);
            cmbStatus.Width = 170;

            ConfigurarBotao(
                btnAtualizar,
                "Atualizar lista",
                Color.FromArgb(79, 70, 229));

            btnAtualizar.Location = new Point(345, 7);
            btnAtualizar.Size = new Size(145, 38);

            painelFiltro.Controls.Add(cmbStatus);
            painelFiltro.Controls.Add(btnAtualizar);

            layout.Controls.Add(painelFiltro, 0, 2);

            // Título da lista

            var tituloPedidos = CriarTitulo(
                "Pedidos cadastrados");

            layout.Controls.Add(tituloPedidos, 0, 3);

            // Grid de pedidos

            ConfigurarGrid(gridPedidos);

            gridPedidos.Dock = DockStyle.Fill;

            gridPedidos.Columns.Add("Id", "Pedido");
            gridPedidos.Columns.Add("Fornecedor", "Fornecedor");
            gridPedidos.Columns.Add("Data", "Data do pedido");
            gridPedidos.Columns.Add("Valor", "Valor total");
            gridPedidos.Columns.Add("Status", "Status");

            gridPedidos.Columns["Id"]!.Width = 75;

            gridPedidos.Columns["Fornecedor"]!.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            gridPedidos.Columns["Data"]!.Width = 130;
            gridPedidos.Columns["Valor"]!.Width = 140;
            gridPedidos.Columns["Status"]!.Width = 130;

            layout.Controls.Add(gridPedidos, 0, 4);

            // Título dos itens

            var tituloItens = CriarTitulo(
                "Produtos do pedido selecionado");

            layout.Controls.Add(tituloItens, 0, 5);

            // Grid dos produtos

            ConfigurarGrid(gridItens);

            gridItens.Dock = DockStyle.Fill;

            gridItens.Columns.Add("Produto", "Produto");
            gridItens.Columns.Add("Quantidade", "Quantidade");
            gridItens.Columns.Add("Preco", "Preço unitário");
            gridItens.Columns.Add("Subtotal", "Subtotal");

            gridItens.Columns["Produto"]!.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            gridItens.Columns["Quantidade"]!.Width = 120;
            gridItens.Columns["Preco"]!.Width = 150;
            gridItens.Columns["Subtotal"]!.Width = 150;

            layout.Controls.Add(gridItens, 0, 6);

            // Rodapé

            var rodape = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BackColor
            };

            lblDetalhes.Text =
                "Selecione um pedido para visualizar os produtos.";

            lblDetalhes.AutoSize = true;
            lblDetalhes.ForeColor = Color.Gray;
            lblDetalhes.Location = new Point(22, 22);

            ConfigurarBotao(
                btnReceber,
                "Confirmar recebimento",
                Color.FromArgb(16, 185, 129));

            btnReceber.Size = new Size(210, 42);
            btnReceber.Anchor =
                AnchorStyles.Right | AnchorStyles.Top;

            btnReceber.Enabled = false;

            rodape.Controls.Add(lblDetalhes);
            rodape.Controls.Add(btnReceber);

            rodape.Resize += (_, _) =>
            {
                btnReceber.Location = new Point(
                    rodape.ClientSize.Width - btnReceber.Width - 20,
                    10);
            };

            layout.Controls.Add(rodape, 0, 7);
        }

        // ==========================================
        // INDICADORES
        // ==========================================

        private Label CriarIndicador(
            FlowLayoutPanel painel,
            string titulo,
            Color cor)
        {
            var card = new Panel
            {
                Size = new Size(230, 75),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };

            card.Controls.Add(new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Location = new Point(14, 8),
                AutoSize = true
            });

            var valor = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = cor,
                Location = new Point(14, 29),
                AutoSize = true
            };

            card.Controls.Add(valor);
            painel.Controls.Add(card);

            return valor;
        }

        // ==========================================
        // TÍTULOS
        // ==========================================

        private Label CriarTitulo(string texto)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 55),
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 5, 0, 0)
            };
        }

        // ==========================================
        // BOTÕES
        // ==========================================

        private void ConfigurarBotao(
            Button botao,
            string texto,
            Color cor)
        {
            botao.Text = texto;
            botao.BackColor = cor;
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);

            botao.Cursor = Cursors.Hand;
            botao.Size = new Size(150, 42);
        }

        // ==========================================
        // CONFIGURAÇÃO DOS GRIDS
        // ==========================================

        private void ConfigurarGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(79, 70, 229);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            grid.ColumnHeadersHeight = 38;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(224, 231, 255);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(40, 40, 55);

            grid.RowTemplate.Height = 32;
        }

        // ==========================================
        // CARREGAR DADOS
        // ==========================================

        private void CarregarPedidos()
        {
            try
            {
                fornecedores.Clear();
                produtos.Clear();

                foreach (var fornecedor in fornecedorDAO.ListarTodos())
                {
                    fornecedores[fornecedor.Id] =
                        fornecedor.Nome;
                }

                foreach (var produto in produtoDAO.ListarAtivos())
                {
                    produtos[produto.Id] =
                        produto.Nome;
                }

                pedidos = pedidoDAO.Listar();

                AtualizarIndicadores();
                AtualizarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar pedidos:\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // ATUALIZAR INDICADORES
        // ==========================================

        private void AtualizarIndicadores()
        {
            lblTotalPedidos.Text =
                pedidos.Count.ToString();

            lblPendentes.Text =
                pedidos.Count(p => p.Status == "PENDENTE").ToString();

            lblRecebidos.Text =
                pedidos.Count(p => p.Status == "RECEBIDO").ToString();
        }

        // ==========================================
        // ATUALIZAR GRID DE PEDIDOS
        // ==========================================

        private void AtualizarGrid()
        {
            gridPedidos.Rows.Clear();
            gridItens.Rows.Clear();

            string filtro =
                cmbStatus.SelectedItem?.ToString() ?? "Todos";

            foreach (var pedido in pedidos)
            {
                if (filtro != "Todos" &&
                    pedido.Status != filtro)
                {
                    continue;
                }

                string nomeFornecedor =
                    fornecedores.TryGetValue(
                        pedido.FornecedorId,
                        out string? nome)
                        ? nome
                        : $"Fornecedor #{pedido.FornecedorId}";

                int indice = gridPedidos.Rows.Add(
                    pedido.Id,
                    nomeFornecedor,
                    pedido.DataPedido.ToString("dd/MM/yyyy"),
                    pedido.ValorTotal.ToString("C2"),
                    pedido.Status);

                gridPedidos.Rows[indice].Tag = pedido;
            }

            btnReceber.Enabled = false;

            lblDetalhes.Text =
                "Selecione um pedido para visualizar os produtos.";
        }

        // ==========================================
        // MOSTRAR PRODUTOS DO PEDIDO
        // ==========================================

        private void MostrarItensSelecionados()
        {
            gridItens.Rows.Clear();

            if (gridPedidos.CurrentRow?.Tag
                is not PedidoCompra pedido)
            {
                btnReceber.Enabled = false;
                return;
            }

            foreach (var item in pedido.Itens)
            {
                string nomeProduto =
                    produtos.TryGetValue(
                        item.ProdutoId,
                        out string? nome)
                        ? nome
                        : $"Produto #{item.ProdutoId}";

                gridItens.Rows.Add(
                    nomeProduto,
                    item.Quantidade,
                    item.PrecoUnitario.ToString("C2"),
                    item.Subtotal.ToString("C2"));
            }

            btnReceber.Enabled =
                pedido.Status == "PENDENTE";

            lblDetalhes.Text =
                $"Pedido nº {pedido.Id} | " +
                $"Total: {pedido.ValorTotal:C2} | " +
                $"Status: {pedido.Status}";
        }

        // ==========================================
        // CONFIRMAR RECEBIMENTO
        // ==========================================

        private void BtnReceber_Click(object? sender, EventArgs e)
        {
            if (gridPedidos.CurrentRow?.Tag
                is not PedidoCompra pedido)
            {
                MessageBox.Show(
                    "Selecione um pedido.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (pedido.Status != "PENDENTE")
            {
                MessageBox.Show(
                    "Somente pedidos pendentes podem ser recebidos.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                $"Confirma o recebimento do pedido nº {pedido.Id}?\n\n" +
                "Os produtos serão adicionados automaticamente ao estoque.",
                "Confirmar recebimento",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                pedidoDAO.AtualizarStatus(
                    pedido.Id,
                    "RECEBIDO");

                MessageBox.Show(
                    "Pedido recebido com sucesso!\n\n" +
                    "As quantidades dos produtos foram adicionadas ao estoque.",
                    "Recebimento concluído",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CarregarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao confirmar recebimento:\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
