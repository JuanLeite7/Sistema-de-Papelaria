using System;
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

    public FrmLogin()
    {
        Text = "Casa Bella Papelaria - Acesso ao Sistema";
        ClientSize = new Size(1600, 860);
        MinimumSize = new Size(1180, 700);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        DoubleBuffered = true;
        AcceptButton = btnEntrar;

        CarregarFundo();
        CriarControlesDeLogin();
        CarregarUsuarioSalvo();

        Shown += (_, _) =>
        {
            txtUsuario.Focus();
            txtUsuario.SelectionStart = txtUsuario.TextLength;
        };
    }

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
        // Campo Usuário: posicionado sobre a caixa desenhada na imagem.
        txtUsuario.Location = new Point(974, 337);
        txtUsuario.Size = new Size(420, 36);
        txtUsuario.Font = new Font("Segoe UI", 13F);
        txtUsuario.BorderStyle = BorderStyle.None;
        txtUsuario.BackColor = Color.White;
        txtUsuario.ForeColor = Color.FromArgb(35, 45, 65);
        txtUsuario.PlaceholderText = "Digite seu usuário";
        txtUsuario.TabIndex = 0;
        Controls.Add(txtUsuario);

        // Campo Senha.
        txtSenha.Location = new Point(975, 436);
        txtSenha.Size = new Size(365, 36);
        txtSenha.Font = new Font("Segoe UI", 13F);
        txtSenha.BorderStyle = BorderStyle.None;
        txtSenha.BackColor = Color.White;
        txtSenha.ForeColor = Color.FromArgb(35, 45, 65);
        txtSenha.PlaceholderText = "Digite sua senha";
        txtSenha.UseSystemPasswordChar = true;
        txtSenha.TabIndex = 1;
        Controls.Add(txtSenha);

        // Botão real para mostrar ou ocultar a senha.
        btnVisualizarSenha.Text = "◉";
        btnVisualizarSenha.Location = new Point(1342, 429);
        btnVisualizarSenha.Size = new Size(48, 43);
        btnVisualizarSenha.Font = new Font("Segoe UI", 17F);
        btnVisualizarSenha.ForeColor = Color.FromArgb(8, 35, 72);
        btnVisualizarSenha.BackColor = Color.White;
        btnVisualizarSenha.FlatStyle = FlatStyle.Flat;
        btnVisualizarSenha.FlatAppearance.BorderSize = 0;
        btnVisualizarSenha.FlatAppearance.MouseOverBackColor = Color.White;
        btnVisualizarSenha.FlatAppearance.MouseDownBackColor = Color.White;
        btnVisualizarSenha.Cursor = Cursors.Hand;
        btnVisualizarSenha.TabStop = false;
        btnVisualizarSenha.Click += BtnVisualizarSenha_Click;
        Controls.Add(btnVisualizarSenha);

        // Checkbox real para lembrar somente o nome do usuário.
        chkLembrar.Text = "Lembrar meu usuário";
        chkLembrar.Location = new Point(902, 497);
        chkLembrar.Size = new Size(250, 32);
        chkLembrar.Font = new Font("Segoe UI", 12F);
        chkLembrar.ForeColor = Color.Black;
        chkLembrar.BackColor = Color.White;
        chkLembrar.AutoSize = false;
        chkLembrar.TabIndex = 2;
        Controls.Add(chkLembrar);

        // Botão real sobre o botão ilustrado na imagem.
        btnEntrar.Text = "➜    Entrar";
        btnEntrar.Location = new Point(894, 556);
        btnEntrar.Size = new Size(516, 62);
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

        // Cantos arredondados do botão, semelhantes aos da referência.
        AplicarCantosArredondados(btnEntrar, 18);
        btnEntrar.Resize += (_, _) => AplicarCantosArredondados(btnEntrar, 18);

        Controls.Add(btnEntrar);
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
        btnVisualizarSenha.Text = senhaVisivel ? "◎" : "◉";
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
    // AUTENTICAÇÃO ORIGINAL - MYSQL E SESSÃO PRESERVADOS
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
