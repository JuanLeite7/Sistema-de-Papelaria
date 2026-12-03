using Papelaria.Model;
using Papelaria.Util;
using Papelaria.DAO;
using Papelaria.Conexao;

namespace Papelaria.Forms;

public class FrmFornecedores : Form
{
    private readonly ModoCadastro modo;   // <- NOVO

    // ---------- CONTROLES ----------

    private readonly FornecedorDAO dao =
        new FornecedorDAO(ConexaoMySQL.ConnectionString);

    private readonly TextBox txtPesquisa = new()
    {
        PlaceholderText = "Pesquisar por nome ou CNPJ..."
    };

    private readonly DataGridView grid = new();

    private readonly TextBox txtNome = new() { MaxLength = 100 };
    private readonly TextBox txtNomeFantasia = new() { MaxLength = 100 };

    private readonly MaskedTextBox txtCnpj =
        new() { Mask = "00\\.000\\.000\\/0000-00" };

    private readonly MaskedTextBox txtTelefone =
        new() { Mask = "(00) 00000-0000" };

    private readonly TextBox txtEmail = new() { MaxLength = 100 };
    private readonly TextBox txtEndereco = new() { MaxLength = 150 };

    private readonly Button btnNovo =
        Tema.Botao("Novo", Tema.Primaria, 15, 165);

    private readonly Button btnSalvar =
        Tema.Botao("Salvar", Tema.Sucesso, 135, 165);

    private readonly Button btnExcluir =
        Tema.Botao("Excluir", Tema.Perigo, 255, 165);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 735, 165);

    private Fornecedor? fornecedorAtual;

    // ---------- CONSTRUTOR ----------

    public FrmFornecedores(ModoCadastro modo = ModoCadastro.Novo)   // <- MUDOU
    {
        this.modo = modo;                                            // <- NOVO

        Text = modo == ModoCadastro.Edicao                           // <- MUDOU
            ? "Editar Fornecedores"
            : "Cadastro de Fornecedores";

        Font = Tema.Fonte;
        BackColor = Tema.Fundo;
        ClientSize = new Size(900, 660);
        MinimumSize = new Size(916, 700);
        StartPosition = FormStartPosition.CenterParent;

        MontarTela();
        CarregarGrid();
        LimparCampos();
        Tema.AplicarModo(modo, btnNovo, btnSalvar, btnExcluir);      // <- NOVO
    }

    // ---------- MONTAGEM DA TELA ----------

    private void MontarTela()
    {
        // <- MUDOU: cabeçalho depende do modo
        Controls.Add(modo == ModoCadastro.Edicao
            ? Tema.Cabecalho("Editar fornecedores", "Selecione um fornecedor na lista para alterar os dados")
            : Tema.Cabecalho("Fornecedores", "Cadastro de novos fornecedores"));

        // CARTÃO DA LISTA

        var cardLista = Tema.Cartao(20, 92, 860, 320);

        cardLista.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardLista.Controls.Add(
            Tema.Rotulo(
                "Pesquisar por razão social, nome fantasia ou CNPJ",
                15,
                6
            )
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

        // RÓTULOS

        cardForm.Controls.Add(
            Tema.Rotulo("CNPJ *", 15, 15)
        );

        cardForm.Controls.Add(
            Tema.Rotulo("Razão social *", 200, 15)
        );

        cardForm.Controls.Add(
            Tema.Rotulo("Telefone", 595, 15)
        );

        cardForm.Controls.Add(
            Tema.Rotulo("Nome fantasia", 15, 78)
        );

        cardForm.Controls.Add(
            Tema.Rotulo("E-mail", 280, 78)
        );

        cardForm.Controls.Add(
            Tema.Rotulo("Endereço", 565, 78)
        );

        cardForm.Controls.Add(
            Tema.Rotulo("* campos obrigatórios", 15, 140)
        );

        // CAMPOS

        Tema.Campo(txtCnpj, 15, 38, 170);
        Tema.Campo(txtNome, 200, 38, 380);
        Tema.Campo(txtTelefone, 595, 38, 250);

        Tema.Campo(txtNomeFantasia, 15, 101, 250);
        Tema.Campo(txtEmail, 280, 101, 270);
        Tema.Campo(txtEndereco, 565, 101, 280);

        btnFechar.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        // ADICIONAR CONTROLES

        cardForm.Controls.AddRange(new Control[]
        {
            txtCnpj,
            txtNome,
            txtNomeFantasia,
            txtTelefone,
            txtEmail,
            txtEndereco,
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
            grid.DataSource = null;

            grid.DataSource =
                ListarFornecedores(txtPesquisa.Text.Trim());

            // AJUSTES DAS COLUNAS

            if (grid.Columns["Id"] is { } colId)
            {
                colId.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                colId.Width = 50;
            }

            if (grid.Columns["Nome"] is { } colNome)
                colNome.HeaderText = "Razão social";

            if (grid.Columns["NomeFantasia"] is { } colFantasia)
                colFantasia.HeaderText = "Nome fantasia";

            if (grid.Columns["Cnpj"] is { } colCnpj)
                colCnpj.HeaderText = "CNPJ";

            if (grid.Columns["Endereco"] is { } colEnd)
                colEnd.HeaderText = "Endereço";

            if (grid.Columns["Email"] is { } colEmail)
                colEmail.HeaderText = "E-mail";

            grid.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar fornecedores: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0 ||
            grid.SelectedRows[0].DataBoundItem is not Fornecedor f)
        {
            fornecedorAtual = null;
            btnExcluir.Enabled = false;
            if (modo == ModoCadastro.Edicao) btnSalvar.Enabled = false;
            return;
        }

        fornecedorAtual = f;
        btnExcluir.Enabled = true;

        if (modo == ModoCadastro.Novo)
            return;

        txtNome.Text = f.Nome;
        txtNomeFantasia.Text = f.NomeFantasia;
        txtCnpj.Text = f.Cnpj;
        txtTelefone.Text = f.Telefone;
        txtEmail.Text = f.Email;
        txtEndereco.Text = f.Endereco;

        btnSalvar.Enabled = true;
    }

    // ---------- AÇÕES ----------

    private void LimparCampos()
    {
        fornecedorAtual = null;

        txtCnpj.Clear();
        txtNome.Clear();
        txtNomeFantasia.Clear();
        txtTelefone.Clear();
        txtEmail.Clear();
        txtEndereco.Clear();

        grid.ClearSelection();

        btnSalvar.Enabled = modo == ModoCadastro.Novo;   // <- NOVO
        btnExcluir.Enabled = false;

        txtNome.Focus();
    }

    // ---------- VALIDAÇÃO ----------

    private bool ValidarCampos()
    {
        if (!txtCnpj.MaskCompleted)
        {
            Aviso("Informe o CNPJ completo.", txtCnpj);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Aviso("Informe a razão social do fornecedor.", txtNome);
            return false;
        }

        if (
            !string.IsNullOrWhiteSpace(txtEmail.Text) &&
            !txtEmail.Text.Contains('@')
        )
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

    // ---------- SALVAR FORNECEDOR ----------

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        // <- NOVO: na edição, só salva se tiver fornecedor selecionado
        if (modo == ModoCadastro.Edicao && fornecedorAtual == null)
        {
            MessageBox.Show(
                "Selecione um fornecedor na lista para editar.",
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
            var f = modo == ModoCadastro.Novo
                ? new Fornecedor()
                : fornecedorAtual!;

            f.Nome = txtNome.Text.Trim();
            f.NomeFantasia = txtNomeFantasia.Text.Trim();
            f.Cnpj = txtCnpj.Text;
            f.Telefone = txtTelefone.Text;
            f.Email = txtEmail.Text.Trim();
            f.Endereco = txtEndereco.Text.Trim();

            SalvarFornecedor(f);

            MessageBox.Show(
                "Fornecedor salvo com sucesso!",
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
                "Erro ao salvar: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ---------- EXCLUIR FORNECEDOR ----------

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (fornecedorAtual == null)
            return;

        var resp = MessageBox.Show(
            $"Excluir o fornecedor '{fornecedorAtual.Nome}'?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (resp != DialogResult.Yes)
            return;

        try
        {
            ExcluirFornecedor(fornecedorAtual.Id);

            CarregarGrid();

            LimparCampos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao excluir: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ---------- ACESSO AO BANCO DE DADOS ----------

    // LISTAR FORNECEDORES

    private List<Fornecedor> ListarFornecedores(string filtro)
    {
        var fornecedores = dao.ListarTodos();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            fornecedores = fornecedores
                .Where(f =>
                    f.Nome.Contains(
                        filtro,
                        StringComparison.OrdinalIgnoreCase
                    ) ||

                    f.NomeFantasia.Contains(
                        filtro,
                        StringComparison.OrdinalIgnoreCase
                    ) ||

                    f.Cnpj.Contains(filtro)
                )
                .ToList();
        }

        return fornecedores;
    }

    // SALVAR OU ATUALIZAR

    private void SalvarFornecedor(Fornecedor fornecedor)
    {
        if (fornecedor.Id == 0)
        {
            dao.Inserir(fornecedor);
        }
        else
        {
            dao.Atualizar(fornecedor);
        }
    }

    // EXCLUIR FORNECEDOR

    private void ExcluirFornecedor(int id)
    {
        dao.Excluir(id);
    }
}