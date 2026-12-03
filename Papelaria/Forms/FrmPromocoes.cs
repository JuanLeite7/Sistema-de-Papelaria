using Papelaria.Model;
using Papelaria.Util;
using Papelaria.DAO;
using Papelaria.Conexao;

namespace Papelaria.Forms;

public class FrmPromocoes : Form
{
    // ---------- CONTROLES ----------
    public enum ModoTela { Cadastro, Edicao }

    private readonly PromocaoDAO dao =
        new PromocaoDAO(ConexaoMySQL.ConnectionString);

    private readonly ModoTela modo;
    private Control cardLista = null!;
    private Control cardForm = null!;

    private readonly TextBox txtPesquisa = new()
    {
        PlaceholderText = "Pesquisar por nome..."
    };

    private readonly ComboBox cmbFiltroSituacao = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly DataGridView grid = new();

    private readonly TextBox txtNome = new() { MaxLength = 100 };
    private readonly TextBox txtDescricao = new() { MaxLength = 255 };

    private readonly NumericUpDown nudDesconto = new()
    {
        DecimalPlaces = 2,
        Minimum = 0,
        Maximum = 100
    };

    private readonly DateTimePicker dtpInicio = new()
    {
        Format = DateTimePickerFormat.Short
    };

    private readonly DateTimePicker dtpFim = new()
    {
        Format = DateTimePickerFormat.Short
    };

    private readonly CheckBox chkAtiva = new()
    {
        Text = "Promoção ativa",
        Checked = true,
        AutoSize = true
    };

    private readonly Button btnNovo =
        Tema.Botao("Novo", Tema.Primaria, 15, 215);

    private readonly Button btnSalvar =
        Tema.Botao("Salvar", Tema.Sucesso, 135, 215);

    private readonly Button btnExcluir =
        Tema.Botao("Desativar", Tema.Perigo, 255, 215);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 735, 215);

    private Promocao? promocaoAtual;

    // ---------- CONSTRUTOR ----------

    public FrmPromocoes(ModoTela modo = ModoTela.Cadastro)
    {
        this.modo = modo;

        Text = modo == ModoTela.Edicao
            ? "Editar Promoções"
            : "Cadastro de Promoções";

        Font = Tema.Fonte;
        BackColor = Tema.Fundo;

        ClientSize = new Size(900, 740);
        MinimumSize = new Size(916, 780);

        StartPosition = FormStartPosition.CenterParent;

        cmbFiltroSituacao.Items.AddRange(new object[]
        {
            "Todas",
            "Somente ativas",
            "Somente inativas"
        });
        cmbFiltroSituacao.SelectedIndex = 0;

        MontarTela();

        CarregarGrid();

        LimparCampos();

        Tema.AplicarModo(
            modo == ModoTela.Edicao ? ModoCadastro.Edicao : ModoCadastro.Novo,
            btnNovo, btnSalvar, btnExcluir);
    }

    // ---------- MONTAGEM DA TELA ----------

    private void MontarTela()
    {
        var (titulo, subtitulo) = modo == ModoTela.Edicao
            ? ("Editar promoções", "Selecione uma promoção na lista para alterar os dados")
            : ("Promoções", "Cadastro de novas promoções");

        Controls.Add(Tema.Cabecalho(titulo, subtitulo));

        // CARTÃO DA LISTA

        cardLista = Tema.Cartao(20, 92, 860, 320);

        cardLista.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        cardLista.Controls.Add(
            Tema.Rotulo("Pesquisar por nome da promoção", 15, 6)
        );

        cardLista.Controls.Add(
            Tema.Rotulo("Situação", 370, 6)
        );

        Tema.Campo(txtPesquisa, 15, 26, 340);

        Tema.Posicionar(cmbFiltroSituacao, 370, 26, 240);

        // GRID

        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 62);
        grid.Size = new Size(830, 243);

        grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        grid.ReadOnly = true;
        grid.MultiSelect = false;

        cardLista.Controls.Add(
            Tema.Rotulo("Em cinza: promoção inativa", 625, 30)
        );

        cardLista.Controls.AddRange(new Control[]
        {
            txtPesquisa,
            cmbFiltroSituacao,
            grid
        });

        Controls.Add(cardLista);

        // CARTÃO DO FORMULÁRIO

        cardForm = Tema.Cartao(20, 425, 860, 285);

        cardForm.Anchor =
            AnchorStyles.Bottom |
            AnchorStyles.Left |
            AnchorStyles.Right;

        // RÓTULOS

        cardForm.Controls.Add(Tema.Rotulo("Nome *", 15, 10));
        cardForm.Controls.Add(Tema.Rotulo("Desconto (%) *", 410, 10));

        cardForm.Controls.Add(Tema.Rotulo("Descrição", 15, 68));

        cardForm.Controls.Add(Tema.Rotulo("Data de início *", 15, 126));
        cardForm.Controls.Add(Tema.Rotulo("Data final *", 205, 126));

        cardForm.Controls.Add(
            Tema.Rotulo(
                "* campos obrigatórios. Desativar uma promoção não apaga o registro.",
                15,
                180
            )
        );

        // CAMPOS

        Tema.Campo(txtNome, 15, 33, 380);
        Tema.Posicionar(nudDesconto, 410, 33, 170);

        Tema.Campo(txtDescricao, 15, 91, 830);

        Tema.Posicionar(dtpInicio, 15, 149, 170);
        Tema.Posicionar(dtpFim, 205, 149, 170);

        chkAtiva.Location = new Point(410, 152);

        btnFechar.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        cardForm.Controls.AddRange(new Control[]
        {
            txtNome,
            nudDesconto,
            txtDescricao,
            dtpInicio,
            dtpFim,
            chkAtiva,
            btnNovo,
            btnSalvar,
            btnExcluir,
            btnFechar
        });

        Controls.Add(cardForm);

        // EVENTOS

        txtPesquisa.TextChanged += (_, _) => CarregarGrid();

        cmbFiltroSituacao.SelectedIndexChanged += (_, _) => CarregarGrid();

        grid.SelectionChanged += Grid_SelectionChanged;

        grid.CellFormatting += Grid_CellFormatting;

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

            grid.DataSource = ListarPromocoes(
                txtPesquisa.Text.Trim(),
                cmbFiltroSituacao.SelectedIndex);

            if (grid.Columns["Id"] is { } colId)
            {
                colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                colId.Width = 50;
            }

            if (grid.Columns["Descricao"] is { } colDesc)
                colDesc.HeaderText = "Descrição";

            if (grid.Columns["PercentualDesconto"] is { } colPerc)
            {
                colPerc.HeaderText = "Desconto (%)";
                colPerc.DefaultCellStyle.Format = "N2";
            }

            if (grid.Columns["DataInicio"] is { } colIni)
            {
                colIni.HeaderText = "Início";
                colIni.DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (grid.Columns["DataFim"] is { } colFim)
            {
                colFim.HeaderText = "Fim";
                colFim.DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (grid.Columns["Status"] is { } colStatus)
                colStatus.HeaderText = "Ativa";

            grid.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar promoções: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ---------- FORMATAÇÃO (INATIVAS EM CINZA) ----------

    private void Grid_CellFormatting(
        object? sender,
        DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (grid.Rows[e.RowIndex].DataBoundItem is Promocao p && !p.Status)
            e.CellStyle.ForeColor = SystemColors.GrayText;
    }

    // ---------- SELECIONAR PROMOÇÃO ----------

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0 ||
            grid.SelectedRows[0].DataBoundItem is not Promocao p)
        {
            promocaoAtual = null;
            btnExcluir.Enabled = false;
            if (modo == ModoTela.Edicao) btnSalvar.Enabled = false;
            return;
        }

        promocaoAtual = p;
        btnExcluir.Enabled = true;

        // No modo cadastro a lista é só referência
        if (modo == ModoTela.Cadastro)
            return;

        txtNome.Text = p.Nome;
        txtDescricao.Text = p.Descricao;

        nudDesconto.Value = Math.Min(nudDesconto.Maximum,
                            Math.Max(nudDesconto.Minimum, p.PercentualDesconto));

        dtpInicio.Value = p.DataInicio;
        dtpFim.Value = p.DataFim;

        chkAtiva.Checked = p.Status;

        btnSalvar.Enabled = true;
    }

    // ---------- LIMPAR CAMPOS ----------

    private void LimparCampos()
    {
        promocaoAtual = null;

        txtNome.Clear();
        txtDescricao.Clear();

        nudDesconto.Value = 0;

        dtpInicio.Value = DateTime.Today;
        dtpFim.Value = DateTime.Today.AddDays(7);

        chkAtiva.Checked = true;

        grid.ClearSelection();

        btnSalvar.Enabled = modo != ModoTela.Edicao;
        btnExcluir.Enabled = false;

        txtNome.Focus();
    }

    // ---------- VALIDAÇÃO ----------

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Aviso("Informe o nome da promoção.", txtNome);
            return false;
        }

        if (nudDesconto.Value <= 0 || nudDesconto.Value > 100)
        {
            Aviso("O desconto deve ser maior que 0 e no máximo 100.", nudDesconto);
            return false;
        }

        if (dtpFim.Value.Date < dtpInicio.Value.Date)
        {
            Aviso("A data final não pode ser anterior à data inicial.", dtpFim);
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

    // ---------- SALVAR PROMOÇÃO ----------

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (modo == ModoTela.Edicao && promocaoAtual == null)
        {
            MessageBox.Show(
                "Selecione uma promoção na lista para editar.",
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
            // Objeto novo: se der erro no banco, a linha da grade não fica alterada
            var p = new Promocao
            {
                Id = modo == ModoTela.Edicao ? promocaoAtual!.Id : 0,
                Nome = txtNome.Text.Trim(),
                Descricao = txtDescricao.Text.Trim(),
                PercentualDesconto = nudDesconto.Value,
                DataInicio = dtpInicio.Value.Date,
                DataFim = dtpFim.Value.Date,
                Status = chkAtiva.Checked
            };

            SalvarPromocao(p);

            MessageBox.Show(
                "Promoção salva com sucesso!",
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

    // ---------- DESATIVAR PROMOÇÃO ----------

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (promocaoAtual == null)
            return;

        var resp = MessageBox.Show(
            $"Desativar a promoção '{promocaoAtual.Nome}'?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (resp != DialogResult.Yes)
            return;

        try
        {
            dao.Excluir(promocaoAtual.Id);

            CarregarGrid();

            LimparCampos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao desativar: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ---------- ACESSO AO BANCO DE DADOS ----------

    // situacao: 0 = todas, 1 = ativas, 2 = inativas
    private List<Promocao> ListarPromocoes(string filtro, int situacao)
    {
        IEnumerable<Promocao> lista = dao.ListarTodos();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            lista = lista.Where(p =>
                p.Nome.Contains(filtro, StringComparison.OrdinalIgnoreCase));
        }

        if (situacao == 1)
            lista = lista.Where(p => p.Status);
        else if (situacao == 2)
            lista = lista.Where(p => !p.Status);

        return lista.ToList();
    }

    private void SalvarPromocao(Promocao promocao)
    {
        if (promocao.Id == 0)
            dao.Inserir(promocao);
        else
            dao.Atualizar(promocao);
    }
}