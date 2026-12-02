using Papelaria.Util;
using System.Drawing.Drawing2D;
using System.Globalization;
using static Papelaria.Forms.FrmProdutos;

namespace Papelaria.Forms;

public class FrmPrincipal : Form
{
    private enum Icone { Inicio, Venda, Compra, Estoque, Cadastro, Alterar, Sair }

    private sealed record Atalho(string Texto, Color Cor, Action Acao);

    private static readonly Color FundoLateral = Color.FromArgb(248, 248, 248);
    private static readonly Color BordaClara = Color.FromArgb(221, 221, 221);
    private static readonly Color IconeInativo = Color.FromArgb(110, 110, 110);
    private const int LarguraLateral = 220;

    // Tamanho dos botões quadrados das páginas (Venda, Compra, Estoque, Cadastro, Alterar)
    private const int LarguraBotaoPagina = 230;
    private const int AlturaBotaoPagina = 95;

    // Tamanho dos botões maiores da tela inicial
    private const int LarguraBotaoInicio = 280;
    private const int AlturaBotaoInicio = 120;

    private readonly string usuarioLogado;
    private readonly string perfilLogado;
    public bool Deslogou { get; private set; }

    private readonly Panel conteudo = new() { Dock = DockStyle.Fill, BackColor = Tema.Fundo };
    private readonly List<ItemMenu> itens = new();

    public FrmPrincipal(string usuario, string perfil)
    {
        usuarioLogado = usuario;
        perfilLogado = string.IsNullOrWhiteSpace(perfil) ? "—" : perfil;

        Text = "Papelaria - Sistema de Gerenciamento";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 650);
        Font = Tema.Fonte;
        BackColor = Tema.Fundo;

        Controls.Add(conteudo);   // Fill primeiro
        MontarMenuLateral();      // Left depois
        MontarBarraTopo();        // Top por último

        MostrarDashboard();       // tela inicial (clique no nome da loja volta pra cá)
    }

    // ---------- BARRA DO TOPO (logo + usuário + sair) ----------
    private void MontarBarraTopo()
    {
        var topo = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Tema.Sidebar };

        var logo = new Label
        {
            Text = "Papelaria Casa Bella",
            Dock = DockStyle.Left,
            Width = LarguraLateral + 60,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            Cursor = Cursors.Hand
        };
        logo.Click += (_, _) => MostrarDashboard();

        // Último adicionado encosta primeiro na borda direita:
        // Usuário fica à esquerda do Perfil
        topo.Controls.Add(CriarEtiqueta("Usuário", usuarioLogado, Tema.Primaria));
        topo.Controls.Add(CriarEtiqueta("Perfil", perfilLogado, CorDoPerfil(perfilLogado)));
        topo.Controls.Add(logo);
        Controls.Add(topo);
    }

    // Etiqueta colorida (estilo "selo") com largura calculada pelo texto
    private static Panel CriarEtiqueta(string rotulo, string valor, Color fundo)
    {
        var fonte = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        var texto = $"{rotulo}: {valor}";
        int largura = TextRenderer.MeasureText(texto, fonte).Width + 28;

        var lbl = new Label
        {
            Text = texto,
            Dock = DockStyle.Fill,
            Font = fonte,
            ForeColor = Color.White,
            BackColor = fundo,
            TextAlign = ContentAlignment.MiddleCenter
        };

        return new Panel
        {
            Dock = DockStyle.Right,
            Width = largura + 12,
            Padding = new Padding(6, 10, 6, 10),
            BackColor = Tema.Sidebar,
            Controls = { lbl }
        };
    }

    private static Color CorDoPerfil(string perfil) => perfil.Trim().ToLowerInvariant() switch
    {
        "administrador" or "admin" => Tema.Perigo,
        "vendedor" => Tema.Sucesso,
        "estoquista" => Tema.Alerta,
        _ => Tema.Primaria
    };

    // ---------- MENU LATERAL ----------
    private void MontarMenuLateral()
    {
        var lateral = new Panel { Dock = DockStyle.Left, Width = LarguraLateral, BackColor = FundoLateral };

        var borda = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = BordaClara };

        var lista = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = FundoLateral,
            Padding = new Padding(0, 8, 0, 0)
        };

        lista.Controls.Add(Item("Início", "Resumo do dia", Icone.Inicio, MostrarDashboard));
        lista.Controls.Add(Item("Venda", "Nova venda, Histórico, Relatório", Icone.Venda, MostrarVenda));
        lista.Controls.Add(Item("Compra", "Pedidos a fornecedores", Icone.Compra, MostrarCompra));
        lista.Controls.Add(Item("Estoque", "Entrada, Saída, Consulta", Icone.Estoque, MostrarEstoque));
        lista.Controls.Add(Item("Cadastro", "Clientes, Produtos, Fornecedores", Icone.Cadastro, MostrarCadastro));
        lista.Controls.Add(Item("Alterar", "Editar e excluir cadastros", Icone.Alterar, MostrarAlterar));

        // Botão Sair no rodapé do menu lateral
        var sair = new ItemMenu("Sair", "Voltar ao login", Icone.Sair, LarguraLateral - 1)
        {
            Dock = DockStyle.Bottom
        };
        sair.Clicado += Sair;

        // Ordem: Fill primeiro; a borda por último para ocupar a altura toda
        lateral.Controls.Add(lista);
        lateral.Controls.Add(sair);
        lateral.Controls.Add(borda);
        Controls.Add(lateral);
    }

    private void Sair()
    {
        var r = MessageBox.Show("Deseja sair e voltar para a tela de login?",
            "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r == DialogResult.Yes)
        {
            Deslogou = true;
            Close();
        }
    }

    private ItemMenu Item(string titulo, string subtitulo, Icone icone, Action abrir)
    {
        var item = new ItemMenu(titulo, subtitulo, icone, LarguraLateral - 1);
        item.Clicado += () =>
        {
            MarcarItem(item);
            abrir();
        };
        itens.Add(item);
        return item;
    }

    private void MarcarItem(ItemMenu? ativo)
    {
        foreach (var i in itens) i.Marcar(i == ativo);
    }

    // ---------- PÁGINAS ----------
    private void Navegar(Panel pagina)
    {
        conteudo.SuspendLayout();
        foreach (Control c in conteudo.Controls) c.Dispose();
        conteudo.Controls.Clear();
        pagina.Dock = DockStyle.Fill;
        conteudo.Controls.Add(pagina);
        conteudo.ResumeLayout();
    }

    private void MostrarVenda() => Navegar(MontarPagina(
     "Venda", "Registre vendas e acompanhe o histórico.",
     new[]
     {
        new Atalho("Nova venda", Tema.Sucesso, () => { new FrmNovaVenda().ShowDialog(); }),
        // TODO: quando criar a tela: new FrmDevolucao().ShowDialog();
        new Atalho("Devolução", Tema.Alerta, () => { EmConstrucao("Devolução"); }),
        new Atalho("Histórico", Tema.Primaria, () => { new FrmHistoricoVendas().ShowDialog(); }),
        new Atalho("Relatório", Tema.Primaria, () => { EmConstrucao("Relatório de Vendas"); })
     },
     new PainelVendas()));


    // TODO: quando criar as telas de compra, trocar EmConstrucao por: new FrmNovaCompra().ShowDialog();
    private void MostrarCompra() => Navegar(MontarPagina(
        "Compra", "Faça pedidos de compra aos fornecedores.",
        new Atalho("Novo pedido", Tema.Sucesso, () => { EmConstrucao("Novo Pedido de Compra"); }),
        new Atalho("Histórico", Tema.Primaria, () => { EmConstrucao("Histórico de Compras"); }),
        new Atalho("Fornecedores", Tema.Primaria, () => { new FrmFornecedores().ShowDialog(); })));

    private void MostrarEstoque() => Navegar(MontarPagina(
        "Estoque", "Controle entradas, saídas e verifique o estoque.",
        new Atalho("Entrada", Tema.Sucesso, () => { new FrmMovimentacaoEstoque("Entrada").ShowDialog(); }),
        new Atalho("Saída", Tema.Perigo, () => { new FrmMovimentacaoEstoque("Saída").ShowDialog(); }),
        new Atalho("Consulta Estoque", Tema.Alerta, () => { new FrmConsultaEstoque().ShowDialog(); }),
        new Atalho("Produtos", Tema.Primaria, () => { new FrmProdutos(ModoTela.Consulta).ShowDialog(); })));

    private void MostrarCadastro() => Navegar(MontarPagina(
        "Cadastro", "Gerencie clientes, produtos e demais registros.",
        new Atalho("Clientes", Tema.Primaria, () => { new FrmClientes().ShowDialog(); }),
        new Atalho("Produtos", Tema.Primaria, () => { new FrmProdutos().ShowDialog(); }),
        new Atalho("Fornecedores", Tema.Primaria, () => { new FrmFornecedores().ShowDialog(); }),
        new Atalho("Categorias", Tema.Primaria, () => { new FrmCategorias().ShowDialog(); }),
        //new Atalho("Promoções", Tema.Primaria, () => { new FrmPromocoes().ShowDialog(); }),
        new Atalho("Usuários", Tema.Primaria, () => { new FrmUsuarios().ShowDialog(); })));


    // Altera/exclui os cadastros existentes. Por enquanto abre as mesmas telas do Cadastro;
    // se quiser telas separadas (ex.: FrmAlterarClientes), é só trocar aqui.
    private void MostrarAlterar() => Navegar(MontarPagina(
        "Alterar", "Altere ou exclua cadastros já existentes.",
        new Atalho("Clientes", Tema.Primaria, () => { new FrmClientes().ShowDialog(); }),
        new Atalho("Produtos", Tema.Primaria, () => { new FrmProdutos().ShowDialog(); }),
        new Atalho("Fornecedores", Tema.Primaria, () => { new FrmFornecedores().ShowDialog(); }),
        new Atalho("Categorias", Tema.Primaria, () => { new FrmCategorias().ShowDialog(); }),
        new Atalho("Usuários", Tema.Primaria, () => { new FrmUsuarios().ShowDialog(); })));

    /// <summary>
    /// Página no estilo da imagem: título grande com o subtítulo logo abaixo
    /// e, embaixo do título, os botões coloridos quadrados.
    /// </summary>
    private static Panel MontarPagina(string titulo, string subtitulo, params Atalho[] atalhos)
     => MontarPagina(titulo, subtitulo, atalhos, null);

    /// <summary>Igual à anterior, mas com um controle extra (ex.: lista) que ocupa o resto da tela.</summary>
    private static Panel MontarPagina(string titulo, string subtitulo, Atalho[] atalhos, Control? extra)
    {
        var pagina = new Panel { BackColor = Tema.Fundo };

        var botoes = CriarBotoes(LarguraBotaoPagina, AlturaBotaoPagina, atalhos);
        var cabecalho = CriarCabecalho(titulo, subtitulo);

        // Dock: Fill primeiro, depois os Top (último adicionado fica no topo)
        if (extra != null) pagina.Controls.Add(extra);
        pagina.Controls.Add(botoes);
        pagina.Controls.Add(cabecalho);

        return pagina;
    }

    private static Panel CriarBotoes(int largura, int altura, params Atalho[] atalhos)
    {
        var painel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = altura + 30,
            BackColor = Tema.Fundo,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(24, 10, 0, 0)
        };

        foreach (var a in atalhos)
        {
            var b = Tema.Botao(a.Texto, a.Cor, 0, 0, largura, altura);
            b.Size = new Size(largura, altura);
            b.Font = new Font("Segoe UI", altura >= 110 ? 13F : 10.5F, FontStyle.Bold);
            b.Margin = new Padding(0, 0, 22, 0);
            b.Click += (_, _) => a.Acao();
            painel.Controls.Add(b);
        }

        return painel;
    }

    private static Panel CriarCabecalho(string titulo, string subtitulo)
    {
        var cab = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = Tema.Fundo };

        var lblTitulo = new Label
        {
            Text = titulo,
            Font = Tema.FonteTitulo,
            ForeColor = Tema.Texto,
            Location = new Point(24, 16),
            AutoSize = true
        };
        cab.Controls.Add(lblTitulo);

        // subtítulo embaixo do título
        var lblSub = new Label
        {
            Text = subtitulo,
            ForeColor = Tema.TextoSuave,
            AutoSize = true
        };
        lblSub.Location = new Point(26, 16 + lblTitulo.PreferredHeight + 2);
        cab.Controls.Add(lblSub);

        return cab;
    }

    // ---------- DASHBOARD (tela inicial) ----------
    private void MostrarDashboard()
    {
        MarcarItem(itens.Count > 0 ? itens[0] : null);

        var pagina = new Panel { BackColor = Tema.Fundo };

        // Atalhos rápidos: botões maiores embaixo do cumprimento
        var botoes = CriarBotoes(LarguraBotaoInicio, AlturaBotaoInicio,
            new Atalho("Nova venda", Tema.Sucesso, () => { new FrmNovaVenda().ShowDialog(); }),
            new Atalho("Estoque", Tema.Primaria, () => { new FrmConsultaEstoque().ShowDialog(); }),
            new Atalho("Clientes", Tema.Primaria, () => { new FrmClientes().ShowDialog(); }));

        var cabecalho = CriarCabecalho(
            $"Olá, {usuarioLogado}!",
            DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR")));

        // TODO: trocar valores fixos por consultas do DAO
        var cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 140,
            BackColor = Tema.Fundo,
            WrapContents = false,
            Padding = new Padding(24, 10, 0, 0)
        };
        cards.Controls.Add(Tema.CartaoIndicador("Produtos cadastrados", "0", Tema.Primaria));
        cards.Controls.Add(Tema.CartaoIndicador("Vendas hoje", "0", Tema.Sucesso));
        cards.Controls.Add(Tema.CartaoIndicador("Faturamento hoje", "R$ 0,00", Tema.Alerta));

        // Top: último adicionado fica em cima → cabeçalho, botões, cards
        pagina.Controls.Add(cards);
        pagina.Controls.Add(botoes);
        pagina.Controls.Add(cabecalho);

        Navegar(pagina);
    }

    // ---------- ITEM DO MENU LATERAL (ícone + título + subtítulo) ----------
    private sealed class ItemMenu : Panel
    {
        private readonly Icone tipo;
        private readonly PictureBox figura = new()
        {
            SizeMode = PictureBoxSizeMode.AutoSize,
            Location = new Point(16, 15),
            BackColor = Color.Transparent
        };
        private readonly Label lblTitulo = new()
        {
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            Location = new Point(54, 8),
            AutoSize = true
        };
        private readonly Label lblSub = new()
        {
            Font = new Font("Segoe UI", 7.5F),
            Location = new Point(55, 31),
            AutoSize = false,
            AutoEllipsis = true,
            Size = new Size(150, 16)
        };
        private bool ativo;

        public event Action? Clicado;

        public ItemMenu(string titulo, string subtitulo, Icone icone, int largura)
        {
            tipo = icone;
            Size = new Size(largura, 58);
            Margin = new Padding(0);
            Cursor = Cursors.Hand;

            lblTitulo.Text = titulo;
            lblSub.Text = subtitulo;
            Controls.AddRange(new Control[] { figura, lblTitulo, lblSub });

            foreach (Control c in new Control[] { this, figura, lblTitulo, lblSub })
            {
                c.Click += (_, _) => Clicado?.Invoke();
                c.MouseEnter += (_, _) => { if (!ativo) BackColor = Color.FromArgb(236, 236, 236); };
                c.MouseLeave += (_, _) => { if (!ativo) BackColor = FundoLateral; };
                if (c != this) c.Cursor = Cursors.Hand;
            }

            Marcar(false);
        }

        public void Marcar(bool marcado)
        {
            ativo = marcado;
            BackColor = marcado ? Tema.Sucesso : FundoLateral;
            lblTitulo.ForeColor = marcado ? Color.White : Tema.Texto;
            lblSub.ForeColor = marcado ? Color.White : Tema.TextoSuave;

            figura.Image?.Dispose();
            figura.Image = CriarIcone(tipo, marcado ? Color.White : IconeInativo, 26);
        }
    }

    // ---------- ÍCONES DE CONTORNO (desenhados em código, sem arquivos externos) ----------
    private static Bitmap CriarIcone(Icone tipo, Color cor, int tamanho)
    {
        var bmp = new Bitmap(tamanho, tamanho);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);
        g.ScaleTransform(tamanho / 24f, tamanho / 24f); // desenha numa grade de 24x24

        using var pen = new Pen(cor, 1.6f)
        {
            LineJoin = LineJoin.Round,
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        static PointF[] P(params float[] v)
        {
            var pts = new PointF[v.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new PointF(v[i * 2], v[i * 2 + 1]);
            return pts;
        }

        switch (tipo)
        {
            case Icone.Inicio: // casinha
                g.DrawLines(pen, P(3, 11, 12, 3, 21, 11));
                g.DrawPolygon(pen, P(5, 10, 5, 21, 19, 21, 19, 10));
                g.DrawRectangle(pen, 10, 14, 4, 7);
                break;

            case Icone.Cadastro: // folha de papel com canto dobrado e linhas de texto
                g.DrawPolygon(pen, P(6, 3, 14, 3, 19, 8, 19, 21, 6, 21));
                g.DrawLines(pen, P(14, 3, 14, 8, 19, 8));
                g.DrawLine(pen, 9, 13, 16, 13);
                g.DrawLine(pen, 9, 17, 16, 17);
                break;

            case Icone.Estoque: // caixa de papelão
                g.DrawPolygon(pen, P(12, 3, 21, 7.5f, 21, 16.5f, 12, 21, 3, 16.5f, 3, 7.5f));
                g.DrawLines(pen, P(3, 7.5f, 12, 12, 21, 7.5f));
                g.DrawLine(pen, 12, 12, 12, 21);
                g.DrawLine(pen, 7.5f, 5.25f, 16.5f, 9.75f); // fita da caixa
                break;

            case Icone.Venda: // caixa registradora
                g.DrawRectangle(pen, 8, 3, 8, 5);                  // visor
                g.DrawLine(pen, 12, 8, 12, 10);                    // haste
                g.DrawPolygon(pen, P(6, 10, 18, 10, 21, 17, 3, 17)); // teclado
                g.DrawRectangle(pen, 3, 17, 18, 4);                // gaveta
                g.DrawEllipse(pen, 7.6f, 12.8f, 0.8f, 0.8f);       // teclas
                g.DrawEllipse(pen, 11.6f, 12.8f, 0.8f, 0.8f);
                g.DrawEllipse(pen, 15.6f, 12.8f, 0.8f, 0.8f);
                break;

            case Icone.Compra: // carrinho de compras
                g.DrawLines(pen, P(2, 4, 5, 4, 7.5f, 15, 18, 15, 20, 7, 6, 7));
                g.DrawEllipse(pen, 7.5f, 17.5f, 3, 3);             // rodas
                g.DrawEllipse(pen, 15.5f, 17.5f, 3, 3);
                break;

            case Icone.Alterar: // lápis
                g.DrawPolygon(pen, P(4, 20, 5, 15, 16, 4, 20, 8, 9, 19));
                g.DrawLine(pen, 14, 6, 18, 10);
                g.DrawLine(pen, 5, 15, 9, 19);
                break;

            case Icone.Sair: // porta com seta saindo
                g.DrawLines(pen, P(10, 3, 4, 3, 4, 21, 10, 21)); // batente da porta
                g.DrawLine(pen, 9, 12, 20, 12);                  // haste da seta
                g.DrawLines(pen, P(16, 8, 20, 12, 16, 16));      // ponta da seta
                break;

        }
        return bmp;
    }

    // Provisório: enquanto a tela não existe. Depois trocar por: new FrmXxx().ShowDialog();
    private static void EmConstrucao(string tela)
        => MessageBox.Show($"Tela '{tela}' ainda em construção.", "Aviso");
}