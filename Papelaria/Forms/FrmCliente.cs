using Papelaria.Model;
using Papelaria.Util;
using Papelaria.Conexao;
using Papelaria.DAO;

namespace Papelaria.Forms;

public class FrmClientes : Form
{
    private readonly ModoCadastro modo;   // <- NOVO

    // ---------- CONTROLES ----------
    private readonly TextBox txtPesquisa = new() { PlaceholderText = "Pesquisar por nome ou CPF..." };
    private readonly DataGridView grid = new();

    private readonly TextBox txtNome = new() { MaxLength = 100 };
    private readonly MaskedTextBox txtCpf = new() { Mask = "000\\.000\\.000-00" };
    private readonly MaskedTextBox txtTelefone = new() { Mask = "(00) 00000-0000" };
    private readonly TextBox txtEmail = new() { MaxLength = 100 };
    private readonly TextBox txtEndereco = new() { MaxLength = 150 };

    private readonly Button btnNovo = Tema.Botao("Novo", Tema.Primaria, 15, 165);
    private readonly Button btnSalvar = Tema.Botao("Salvar", Tema.Sucesso, 135, 165);
    private readonly Button btnExcluir = Tema.Botao("Excluir", Tema.Perigo, 255, 165);
    private readonly Button btnFechar = Tema.Botao("Fechar", Tema.Neutro, 735, 165);

    private readonly ClienteDAO dao = new(ConexaoMySQL.ConnectionString);

    private Cliente? clienteAtual;

    public FrmClientes(ModoCadastro modo = ModoCadastro.Novo)   // <- MUDOU
    {
        this.modo = modo;                                        // <- NOVO

        Text = modo == ModoCadastro.Edicao                       // <- MUDOU
            ? "Editar Clientes"
            : "Cadastro de Clientes";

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
        // <- MUDOU: cabeçalho depende do modo
        Controls.Add(modo == ModoCadastro.Edicao
            ? Tema.Cabecalho("Editar clientes", "Selecione um cliente na lista para alterar os dados")
            : Tema.Cabecalho("Clientes", "Cadastro de novos clientes"));

        // Cartão da lista (pesquisa + grid)
        var cardLista = Tema.Cartao(20, 92, 860, 320);
        cardLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        cardLista.Controls.Add(Tema.Rotulo("Pesquisar por nome ou CPF", 15, 6));

        Tema.Campo(txtPesquisa, 15, 26, 340);
        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 62);
        grid.Size = new Size(830, 243);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        cardLista.Controls.Add(txtPesquisa);
        cardLista.Controls.Add(grid);
        Controls.Add(cardLista);

        // Cartão do formulário
        var cardForm = Tema.Cartao(20, 425, 860, 220);
        cardForm.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        cardForm.Controls.Add(Tema.Rotulo("Nome *", 15, 15));
        cardForm.Controls.Add(Tema.Rotulo("CPF *", 410, 15));
        cardForm.Controls.Add(Tema.Rotulo("Telefone", 595, 15));
        cardForm.Controls.Add(Tema.Rotulo("E-mail", 15, 78));
        cardForm.Controls.Add(Tema.Rotulo("Endereço", 410, 78));
        cardForm.Controls.Add(Tema.Rotulo("* campos obrigatórios", 15, 140));

        Tema.Campo(txtNome, 15, 38, 380);
        Tema.Campo(txtCpf, 410, 38, 170);
        Tema.Campo(txtTelefone, 595, 38, 250);
        Tema.Campo(txtEmail, 15, 101, 380);
        Tema.Campo(txtEndereco, 410, 101, 435);

        btnFechar.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        cardForm.Controls.AddRange(new Control[]
        {
            txtNome, txtCpf, txtTelefone, txtEmail, txtEndereco,
            btnNovo, btnSalvar, btnExcluir, btnFechar
        });

        Controls.Add(cardForm);

        // Eventos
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

            grid.DataSource = dao.ListarClientes(txtPesquisa.Text.Trim());

            // Ajustes das colunas
            if (grid.Columns["Id"] is { } colId)
            {
                colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                colId.Width = 50;
            }

            if (grid.Columns["Cpf"] is { } colCpf)
                colCpf.HeaderText = "CPF";

            if (grid.Columns["Endereco"] is { } colEnd)
                colEnd.HeaderText = "Endereço";

            if (grid.Columns["Email"] is { } colEmail)
                colEmail.HeaderText = "E-mail";

            grid.ClearSelection();   // <- NOVO
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar clientes: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // <- MUDOU: no cadastro não carrega nada; na edição usa SelectedRows
    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0 ||
            grid.SelectedRows[0].DataBoundItem is not Cliente c)
        {
            clienteAtual = null;
            btnExcluir.Enabled = false;
            if (modo == ModoCadastro.Edicao) btnSalvar.Enabled = false;
            return;
        }

        clienteAtual = c;              // serve pro Excluir nos dois modos
        btnExcluir.Enabled = true;

        if (modo == ModoCadastro.Novo)
            return;                    // no cadastro não preenche os campos

        txtNome.Text = c.Nome;
        txtCpf.Text = c.Cpf;
        txtTelefone.Text = c.Telefone;
        txtEmail.Text = c.Email;
        txtEndereco.Text = c.Endereco;

        btnSalvar.Enabled = true;
    }

    // ---------- AÇÕES ----------
    private void LimparCampos()
    {
        clienteAtual = null;

        txtNome.Clear();
        txtCpf.Clear();
        txtTelefone.Clear();
        txtEmail.Clear();
        txtEndereco.Clear();

        grid.ClearSelection();

        btnSalvar.Enabled = modo == ModoCadastro.Novo;   // <- NOVO
        btnExcluir.Enabled = false;
        txtNome.Focus();
    }

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Aviso("Informe o nome do cliente.", txtNome);
            return false;
        }

        if (!txtCpf.MaskCompleted)
        {
            Aviso("Informe o CPF completo.", txtCpf);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !txtEmail.Text.Contains('@'))
        {
            Aviso("E-mail inválido.", txtEmail);
            return false;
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
        // <- NOVO: na edição, só salva se tiver cliente selecionado
        if (modo == ModoCadastro.Edicao && clienteAtual == null)
        {
            MessageBox.Show(
                "Selecione um cliente na lista para editar.",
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
            var c = modo == ModoCadastro.Novo ? new Cliente() : clienteAtual!;

            c.Nome = txtNome.Text.Trim();
            c.Cpf = txtCpf.Text;
            c.Telefone = txtTelefone.Text;
            c.Email = txtEmail.Text.Trim();
            c.Endereco = txtEndereco.Text.Trim();

            // <- MUDOU: decide pelo modo, não pelo Id
            if (modo == ModoCadastro.Novo)
                dao.Inserir(c);
            else
                dao.Atualizar(c);

            MessageBox.Show(
                "Cliente salvo com sucesso!",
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
        if (clienteAtual == null)
            return;

        var resp = MessageBox.Show(
            $"Excluir o cliente '{clienteAtual.Nome}'?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (resp != DialogResult.Yes)
            return;

        try
        {
            dao.Excluir(clienteAtual.Id);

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