using Papelaria.Model;
using Papelaria.Util;
using Papelaria.Conexao;
using Papelaria.DAO;

namespace Papelaria.Forms;

public class FrmUsuarios : Form
{
    private readonly ModoCadastro modo;   // <- NOVO

    // ---------- CONTROLES ----------
    private readonly TextBox txtPesquisa = new()
    {
        PlaceholderText = "Pesquisar por nome ou login..."
    };

    private readonly DataGridView grid = new();

    private readonly TextBox txtNome = new() { MaxLength = 100 };
    private readonly TextBox txtLogin = new() { MaxLength = 50 };

    private readonly ComboBox cmbPerfil = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly TextBox txtSenha = new()
    {
        MaxLength = 50,
        UseSystemPasswordChar = true
    };

    private readonly TextBox txtConfirmar = new()
    {
        MaxLength = 50,
        UseSystemPasswordChar = true
    };

    private readonly CheckBox chkAtivo = new()
    {
        Text = "Usuário ativo",
        Checked = true,
        AutoSize = true
    };

    private readonly Button btnNovo =
        Tema.Botao("Novo", Tema.Primaria, 15, 165);

    private readonly Button btnSalvar =
        Tema.Botao("Salvar", Tema.Sucesso, 135, 165);

    private readonly Button btnExcluir =
        Tema.Botao("Excluir", Tema.Perigo, 255, 165);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 735, 165);

    private readonly UsuarioDAO dao =
        new(ConexaoMySQL.ConnectionString);

    private Usuario? usuarioAtual;

    public FrmUsuarios(ModoCadastro modo = ModoCadastro.Novo)   // <- MUDOU
    {
        this.modo = modo;                                        // <- NOVO

        Text = modo == ModoCadastro.Edicao                       // <- MUDOU
            ? "Editar Usuários"
            : "Cadastro de Usuários";

        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(900, 660);
        MinimumSize = new Size(916, 700);
        StartPosition = FormStartPosition.CenterParent;

        MontarTela();
        CarregarGrid();
        LimparCampos();
        Tema.AplicarModo(modo, btnNovo, btnSalvar, btnExcluir);  // <- NOVO
    }

    // ---------- MONTAGEM DA TELA ----------
    private void MontarTela()
    {
        bool edicao = modo == ModoCadastro.Edicao;

        // <- MUDOU: cabeçalho depende do modo
        Controls.Add(edicao
            ? Tema.Cabecalho("Editar usuários", "Selecione um usuário na lista para alterar os dados")
            : Tema.Cabecalho("Usuários", "Controle de acesso ao sistema"));

        // CARTÃO DA LISTA
        var cardLista = Tema.Cartao(20, 92, 860, 320);

        cardLista.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardLista.Controls.Add(
            Tema.Rotulo("Pesquisar por nome ou login", 15, 6)
        );

        Tema.Campo(txtPesquisa, 15, 26, 340);
        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 62);
        grid.Size = new Size(830, 243);

        grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardLista.Controls.Add(txtPesquisa);
        cardLista.Controls.Add(grid);

        Controls.Add(cardLista);

        // CARTÃO DO FORMULÁRIO
        var cardForm = Tema.Cartao(20, 425, 860, 220);

        cardForm.Anchor =
            AnchorStyles.Bottom |
            AnchorStyles.Left |
            AnchorStyles.Right;

        cmbPerfil.Items.AddRange(new object[]
        {
            "Administrador",
            "Vendedor",
            "Estoquista"
        });

        cardForm.Controls.Add(Tema.Rotulo("Nome *", 15, 15));
        cardForm.Controls.Add(Tema.Rotulo("Login *", 410, 15));
        cardForm.Controls.Add(Tema.Rotulo("Perfil *", 625, 15));

        // <- MUDOU: na edição a senha é opcional
        cardForm.Controls.Add(Tema.Rotulo(edicao ? "Nova senha" : "Senha *", 15, 78));
        cardForm.Controls.Add(Tema.Rotulo(edicao ? "Confirmar nova senha" : "Confirmar senha *", 215, 78));

        cardForm.Controls.Add(
            Tema.Rotulo(
                edicao
                    ? "* obrigatórios. Deixe a senha em branco para mantê-la."
                    : "* campos obrigatórios",
                15,
                140
            )
        );

        Tema.Campo(txtNome, 15, 38, 380);
        Tema.Campo(txtLogin, 410, 38, 200);
        Tema.Posicionar(cmbPerfil, 625, 38, 220);
        Tema.Campo(txtSenha, 15, 101, 185);
        Tema.Campo(txtConfirmar, 215, 101, 180);

        chkAtivo.Font = Tema.Fonte;
        chkAtivo.Location = new Point(410, 103);

        btnFechar.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        cardForm.Controls.AddRange(new Control[]
        {
            txtNome,
            txtLogin,
            cmbPerfil,
            txtSenha,
            txtConfirmar,
            chkAtivo,
            btnNovo,
            btnSalvar,
            btnExcluir,
            btnFechar
        });

        Controls.Add(cardForm);

        // EVENTOS
        txtPesquisa.TextChanged += (_, _) => CarregarGrid();

        grid.SelectionChanged += Grid_SelectionChanged;

        btnNovo.Click += (_, _) => LimparCampos();

        btnSalvar.Click += BtnSalvar_Click;

        btnExcluir.Click += BtnExcluir_Click;

        btnFechar.Click += (_, _) => Close();
    }

    // ---------- GRID ----------
    private void CarregarGrid()
    {
        try
        {
            grid.AutoGenerateColumns = true;

            grid.DataSource = dao.ListarTodos(txtPesquisa.Text.Trim());

            // AJUSTES DAS COLUNAS
            if (grid.Columns["Id"] is { } colId)
            {
                colId.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                colId.Width = 50;
            }

            if (grid.Columns["Senha"] is { } colSenha)
                colSenha.Visible = false;

            if (grid.Columns["Ativo"] is { } colAtivo)
            {
                colAtivo.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                colAtivo.Width = 70;
            }

            grid.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar usuários: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // <- MUDOU: guarda o selecionado (pro Excluir); só preenche na edição
    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0 ||
            grid.SelectedRows[0].DataBoundItem is not Usuario u)
        {
            usuarioAtual = null;
            btnExcluir.Enabled = false;
            if (modo == ModoCadastro.Edicao) btnSalvar.Enabled = false;
            return;
        }

        usuarioAtual = u;
        btnExcluir.Enabled = true;

        if (modo == ModoCadastro.Novo)
            return;   // no cadastro não preenche os campos

        txtNome.Text = u.Nome;
        txtLogin.Text = u.Login;
        cmbPerfil.SelectedItem = u.Perfil;
        chkAtivo.Checked = u.Ativo;

        txtSenha.Clear();
        txtConfirmar.Clear();

        btnSalvar.Enabled = true;
    }

    // ---------- AÇÕES ----------
    private void LimparCampos()
    {
        usuarioAtual = null;

        txtNome.Clear();
        txtLogin.Clear();
        cmbPerfil.SelectedIndex = -1;
        txtSenha.Clear();
        txtConfirmar.Clear();

        chkAtivo.Checked = true;

        grid.ClearSelection();

        btnSalvar.Enabled = modo == ModoCadastro.Novo;   // <- NOVO
        btnExcluir.Enabled = false;

        txtNome.Focus();
    }

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Aviso("Informe o nome do usuário.", txtNome);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtLogin.Text))
        {
            Aviso("Informe o login.", txtLogin);
            return false;
        }

        if (cmbPerfil.SelectedItem is null)
        {
            Aviso("Selecione o perfil.", cmbPerfil);
            return false;
        }

        // SENHA OBRIGATÓRIA NO CADASTRO
        // NA EDIÇÃO, EM BRANCO = MANTER A ATUAL
        bool senhaObrigatoria = modo == ModoCadastro.Novo;   // <- MUDOU

        if (senhaObrigatoria && string.IsNullOrEmpty(txtSenha.Text))
        {
            Aviso("Informe a senha.", txtSenha);
            return false;
        }

        if (!string.IsNullOrEmpty(txtSenha.Text))
        {
            if (txtSenha.Text.Length < 4)
            {
                Aviso("A senha deve ter pelo menos 4 caracteres.", txtSenha);
                return false;
            }

            if (txtSenha.Text != txtConfirmar.Text)
            {
                Aviso("A confirmação não confere com a senha.", txtConfirmar);
                return false;
            }
        }

        return true;
    }

    private static void Aviso(string msg, Control campo)
    {
        MessageBox.Show(
            msg,
            "Atenção",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );

        campo.Focus();
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        // <- NOVO: na edição, só salva se tiver usuário selecionado
        if (modo == ModoCadastro.Edicao && usuarioAtual == null)
        {
            MessageBox.Show(
                "Selecione um usuário na lista para editar.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        if (!ValidarCampos())
            return;

        try
        {
            // <- MUDOU: cadastro sempre cria novo; edição sempre usa o selecionado
            var u = modo == ModoCadastro.Novo ? new Usuario() : usuarioAtual!;

            u.Nome = txtNome.Text.Trim();
            u.Login = txtLogin.Text.Trim();
            u.Perfil = (string)cmbPerfil.SelectedItem!;
            u.Ativo = chkAtivo.Checked;

            if (!string.IsNullOrEmpty(txtSenha.Text))
                u.Senha = txtSenha.Text;

            // <- MUDOU: decide pelo modo, não pelo Id
            if (modo == ModoCadastro.Novo)
                dao.Inserir(u);
            else
                dao.Atualizar(u);

            MessageBox.Show(
                "Usuário salvo com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            CarregarGrid();
            LimparCampos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (usuarioAtual == null)
            return;

        var resp = MessageBox.Show(
            $"Desativar o usuário '{usuarioAtual.Nome}'?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (resp != DialogResult.Yes)
            return;

        try
        {
            dao.Excluir(usuarioAtual.Id);

            CarregarGrid();
            LimparCampos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}