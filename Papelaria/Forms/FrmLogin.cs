using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Papelaria.DAO;
using Papelaria.Model;
using Papelaria.Util;
using Papelaria.Conexao;

namespace Papelaria.Forms;

public class FrmLogin : Form
{
    private readonly TextBox txtUsuario = new();
    private readonly TextBox txtSenha = new();
    private readonly Button btnEntrar = new();
    private readonly Button btnVisualizarSenha = new();
    private readonly CheckBox chkLembrar = new();

    private readonly string arquivoUsuario =
        Path.Combine(Application.UserAppDataPath, "usuario.txt");

    private readonly string arquivoFundo =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
            "CasaBella_Login_Fundo.png");

    private bool senhaVisivel;

    // Tamanho em que as coordenadas foram medidas sobre a imagem
    private static readonly Size TamanhoRef = new(1600, 860);

    // Guarda a área e o tamanho de fonte originais de cada controle
    private readonly Dictionary<Control, (Rectangle Area, float Fonte)> layout = new();

    public FrmLogin()
    {
        Text = "Casa Bella Papelaria - Acesso ao Sistema";
        AutoScaleMode = AutoScaleMode.None;      // evita o Windows bagunçar a escala
        ClientSize = new Size(1280, 688);        // mesma proporção de 1600x860
        MinimumSize = new Size(960, 540);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;                     // mantém a proporção sempre correta
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        DoubleBuffered = true;
        AcceptButton = btnEntrar;

        CarregarFundo();
        CriarControlesDeLogin();
        CarregarUsuarioSalvo();

        Resize += (_, _) => AplicarLayout();
        AplicarLayout();

        Shown += (_, _) =>
        {
            txtUsuario.Focus();
            txtUsuario.SelectionStart = txtUsuario.TextLength;
        };
    }

    // =========================================================
    // LAYOUT PROPORCIONAL
    // =========================================================

    // Registra o controle com as coordenadas medidas em 1600x860
    private void Reg(Control c, int x, int y, int w, int h)
        => layout[c] = (new Rectangle(x, y, w, h), c.Font.Size);

    private void AplicarLayout()
    {
        if (ClientSize.Width == 0 || ClientSize.Height == 0)
            return;

        float fx = (float)ClientSize.Width / TamanhoRef.Width;
        float fy = (float)ClientSize.Height / TamanhoRef.Height;
        float fFonte = Math.Min(fx, fy);

        foreach (var (c, info) in layout)
        {
            c.SetBounds(
                (int)(info.Area.X * fx),
                (int)(info.Area.Y * fy),
                (int)(info.Area.Width * fx),
                (int)(info.Area.Height * fy));

            float novo = info.Fonte * fFonte;

            if (Math.Abs(c.Font.Size - novo) > 0.1f)
            {
                var antiga = c.Font;
                c.Font = new Font(antiga.FontFamily, novo, antiga.Style);
                antiga.Dispose();
            }
        }
    }

    // Mantém a proporção 1600:860 ao redimensionar a janela
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (WindowState == FormWindowState.Normal && ClientSize.Width > 0)
        {
            int alturaIdeal = ClientSize.Width * TamanhoRef.Height / TamanhoRef.Width;

            if (ClientSize.Height != alturaIdeal)
                ClientSize = new Size(ClientSize.Width, alturaIdeal);
        }
    }

    // =========================================================
    // FUNDO E CONTROLES
    // =========================================================

    // A imagem contém a identidade visual e o cenário da papelaria.
    // Os campos e botões abaixo são controles reais e continuam funcionais.
    private void CarregarFundo()
    {
        if (!File.Exists(arquivoFundo))
        {
            MessageBox.Show(
                "Não foi possível localizar a imagem de fundo:\n" +
                arquivoFundo +
                "\n\nAdicione CasaBella_Login_Fundo.png à pasta do projeto " +
                "e configure a propriedade 'Copiar para o diretório de saída'.",
                "Imagem de fundo não encontrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            BackColor = Color.FromArgb(8, 35, 72);
            return;
        }

        using FileStream stream = new(arquivoFundo, FileMode.Open, FileAccess.Read);
        using Image imagemTemporaria = Image.FromStream(stream);
        BackgroundImage = new Bitmap(imagemTemporaria);
        BackgroundImageLayout = ImageLayout.Stretch;
    }

    private void CriarControlesDeLogin()
    {
        // Campo Usuário
        txtUsuario.Font = new Font("Segoe UI", 13F);
        txtUsuario.BorderStyle = BorderStyle.None;
        txtUsuario.BackColor = Color.White;
        txtUsuario.ForeColor = Color.FromArgb(35, 45, 65);
        txtUsuario.PlaceholderText = "Digite seu usuário";
        txtUsuario.TabIndex = 0;
        Controls.Add(txtUsuario);

        // Campo Senha
        txtSenha.Font = new Font("Segoe UI", 13F);
        txtSenha.BorderStyle = BorderStyle.None;
        txtSenha.BackColor = Color.White;
        txtSenha.ForeColor = Color.FromArgb(35, 45, 65);
        txtSenha.PlaceholderText = "Digite sua senha";
        txtSenha.UseSystemPasswordChar = true;
        txtSenha.TabIndex = 1;
        Controls.Add(txtSenha);

        // Botão para mostrar ou ocultar a senha
        // Invisível: o ícone do olho já está desenhado na imagem de fundo
        btnVisualizarSenha.Text = "";
        btnVisualizarSenha.UseVisualStyleBackColor = false;
        btnVisualizarSenha.BackColor = Color.Transparent;
        btnVisualizarSenha.FlatStyle = FlatStyle.Flat;
        btnVisualizarSenha.FlatAppearance.BorderSize = 0;
        btnVisualizarSenha.FlatAppearance.MouseOverBackColor = Color.Transparent;
        btnVisualizarSenha.FlatAppearance.MouseDownBackColor = Color.Transparent;
        btnVisualizarSenha.Cursor = Cursors.Hand;
        btnVisualizarSenha.TabStop = false;
        btnVisualizarSenha.Click += BtnVisualizarSenha_Click;
        Controls.Add(btnVisualizarSenha);

        // Checkbox para lembrar somente o nome do usuário
        // Invisível: a caixa e o texto já estão desenhados na imagem;
        // o controle real só captura o clique e mostra o "check"
        chkLembrar.Text = "";
        chkLembrar.Font = new Font("Segoe UI", 12F);
        chkLembrar.Appearance = Appearance.Button;   // esconde o quadradinho padrão do Windows
        chkLembrar.FlatStyle = FlatStyle.Flat;
        chkLembrar.UseVisualStyleBackColor = false;
        chkLembrar.BackColor = Color.Transparent;
        chkLembrar.FlatAppearance.BorderSize = 0;
        chkLembrar.FlatAppearance.MouseOverBackColor = Color.Transparent;
        chkLembrar.FlatAppearance.MouseDownBackColor = Color.Transparent;
        chkLembrar.FlatAppearance.CheckedBackColor = Color.Transparent;
        chkLembrar.Paint += DesenharCheck;
        chkLembrar.AutoSize = false;
        chkLembrar.TabIndex = 2;
        Controls.Add(chkLembrar);

        // Botão Entrar
        btnEntrar.Text = "➜    Entrar";
        btnEntrar.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        btnEntrar.ForeColor = Color.White;
        btnEntrar.BackColor = Color.FromArgb(8, 58, 113);
        btnEntrar.FlatStyle = FlatStyle.Flat;
        btnEntrar.FlatAppearance.BorderSize = 0;
        btnEntrar.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(5, 47, 96);
        btnEntrar.FlatAppearance.MouseDownBackColor =
            Color.FromArgb(4, 39, 80);
        btnEntrar.Cursor = Cursors.Hand;
        btnEntrar.TabIndex = 3;
        btnEntrar.Click += BtnEntrar_Click;

        // Cantos arredondados (recalculados sempre que o botão muda de tamanho)
        btnEntrar.Resize += (_, _) =>
            AplicarCantosArredondados(btnEntrar, Math.Max(8, btnEntrar.Height / 3));

        Controls.Add(btnEntrar);

        // Posições medidas sobre a imagem em 1600x860
        Reg(txtUsuario, 974, 337, 420, 36);
        Reg(txtSenha, 975, 436, 365, 36);
        Reg(btnVisualizarSenha, 1342, 429, 48, 43);
        Reg(chkLembrar, 905, 486, 250, 32);
        Reg(btnEntrar, 894, 553, 516, 65);
    }

    // Desenha só o "✓" em cima da caixinha que já existe na imagem
    private void DesenharCheck(object? sender, PaintEventArgs e)
    {
        if (!chkLembrar.Checked)
            return;

        float h = chkLembrar.Height;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var pen = new Pen(Color.FromArgb(8, 58, 113), Math.Max(2f, h / 11f))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        e.Graphics.DrawLines(pen, new[]
        {
            new PointF(h * 0.20f, h * 0.52f),
            new PointF(h * 0.38f, h * 0.70f),
            new PointF(h * 0.76f, h * 0.30f)
        });
    }

    private static void AplicarCantosArredondados(Control controle, int raio)
    {
        if (controle.Width <= 0 || controle.Height <= 0)
            return;

        int d = raio * 2;
        using GraphicsPath caminho = new();

        caminho.AddArc(0, 0, d, d, 180, 90);
        caminho.AddArc(controle.Width - d - 1, 0, d, d, 270, 90);
        caminho.AddArc(controle.Width - d - 1,
            controle.Height - d - 1, d, d, 0, 90);
        caminho.AddArc(0, controle.Height - d - 1, d, d, 90, 90);
        caminho.CloseFigure();

        controle.Region?.Dispose();
        controle.Region = new Region(caminho);
    }

    private void BtnVisualizarSenha_Click(object? sender, EventArgs e)
    {
        senhaVisivel = !senhaVisivel;
        txtSenha.UseSystemPasswordChar = !senhaVisivel;
        txtSenha.Focus();
        txtSenha.SelectionStart = txtSenha.TextLength;
    }

    // =========================================================
    // LEMBRAR USUÁRIO
    // =========================================================

    private void CarregarUsuarioSalvo()
    {
        try
        {
            if (File.Exists(arquivoUsuario))
            {
                txtUsuario.Text = File.ReadAllText(arquivoUsuario);
                chkLembrar.Checked = true;
            }
        }
        catch
        {
            // A falha ao ler o usuário salvo não impede o login.
        }
    }

    private void SalvarUsuario()
    {
        try
        {
            if (chkLembrar.Checked)
            {
                Directory.CreateDirectory(Application.UserAppDataPath);
                File.WriteAllText(arquivoUsuario, txtUsuario.Text.Trim());
            }
            else if (File.Exists(arquivoUsuario))
            {
                File.Delete(arquivoUsuario);
            }
        }
        catch
        {
            // A falha ao salvar o usuário não impede o login.
        }
    }

    // =========================================================
    // AUTENTICAÇÃO - MYSQL E SESSÃO PRESERVADOS
    // =========================================================

    private void BtnEntrar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
            string.IsNullOrWhiteSpace(txtSenha.Text))
        {
            MessageBox.Show(
                "Informe usuário e senha.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Usuario? usuario;

        try
        {
            var dao = new UsuarioDAO(ConexaoMySQL.ConnectionString);
            usuario = dao.Autenticar(txtUsuario.Text.Trim(), txtSenha.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao conectar com o banco:\n" + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        if (usuario == null)
        {
            MessageBox.Show(
                "Usuário ou senha inválidos.",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        SalvarUsuario();

        Sessao.UsuarioId = usuario.Id;
        Sessao.UsuarioNome = usuario.Nome;

        var principal = new FrmPrincipal(usuario.Nome, usuario.Perfil);

        principal.FormClosed += (_, _) =>
        {
            if (principal.Deslogou)
            {
                txtUsuario.Clear();
                txtSenha.Clear();
                CarregarUsuarioSalvo();
                Show();
                txtUsuario.Focus();
            }
            else
            {
                Close();
            }
        };

        Hide();
        principal.Show();
    }
}