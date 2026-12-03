using Papelaria.Model;
using Papelaria.Util;
using Papelaria.DAO;
using Papelaria.Conexao;

namespace Papelaria.Forms;

public class FrmProdutos : Form
{
    // ---------- CONTROLES ----------
    public enum ModoTela { Consulta, Cadastro, Edicao }   // <- MUDOU (Edicao)

    private readonly ProdutoDAO dao =
        new ProdutoDAO(ConexaoMySQL.ConnectionString);

    private readonly ModoTela modo;
    private Control cardLista = null!;
    private Control cardForm = null!;

    private readonly TextBox txtPesquisa = new()
    {
        PlaceholderText = "Pesquisar por nome..."
    };

    private readonly ComboBox cmbFiltroCategoria = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly DataGridView grid = new();

    private readonly TextBox txtNome = new() { MaxLength = 100 };
    private readonly TextBox txtDescricao = new() { MaxLength = 255 };
    private readonly TextBox txtCodigoBarras = new() { MaxLength = 50 };

    private readonly ComboBox cmbCategoria = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    private readonly NumericUpDown nudPreco = new()
    {
        DecimalPlaces = 2,
        Maximum = 999999.99m,
        ThousandsSeparator = true
    };

    private readonly NumericUpDown nudEstoque = new()
    {
        Maximum = 999999
    };

    private readonly NumericUpDown nudEstoqueMin = new()
    {
        Maximum = 999999
    };

    private readonly Button btnNovo =
        Tema.Botao("Novo", Tema.Primaria, 15, 215);

    private readonly Button btnSalvar =
        Tema.Botao("Salvar", Tema.Sucesso, 135, 215);

    private readonly Button btnExcluir =
        Tema.Botao("Excluir", Tema.Perigo, 255, 215);

    private readonly Button btnFechar =
        Tema.Botao("Fechar", Tema.Neutro, 735, 215);

    private Produto? produtoAtual;

    private List<Categoria> categorias = new();

    // ---------- CONSTRUTOR ----------

    public FrmProdutos(ModoTela modo = ModoTela.Cadastro)
    {
        this.modo = modo;

        // <- MUDOU: título por modo
        Text = modo switch
        {
            ModoTela.Consulta => "Consulta de Produtos",
            ModoTela.Edicao => "Editar Produtos",
            _ => "Cadastro de Produtos"
        };

        Font = Tema.Fonte;
        BackColor = Tema.Fundo;

        ClientSize = new Size(900, 740);
        MinimumSize = new Size(916, 780);

        StartPosition = FormStartPosition.CenterParent;

        CarregarCategorias();

        MontarTela();

        CarregarGrid();

        LimparCampos();

        // <- NOVO: esconde Novo / mostra Excluir só na edição
        Tema.AplicarModo(
            modo == ModoTela.Edicao ? ModoCadastro.Edicao : ModoCadastro.Novo,
            btnNovo, btnSalvar, btnExcluir);

        AplicarModoConsulta();   // <- renomeado (era AplicarModo)
    }

    // ---------- CATEGORIAS ----------

    private void CarregarCategorias()
    {
        categorias = ListarCategorias();

        cmbCategoria.Items.AddRange(categorias.ToArray());

        cmbFiltroCategoria.Items.Add(
            new Categoria
            {
                Id = 0,
                Nome = "Todas as categorias"
            }
        );

        cmbFiltroCategoria.Items.AddRange(categorias.ToArray());

        cmbFiltroCategoria.SelectedIndex = 0;
    }

    // ---------- MONTAGEM DA TELA ----------

    private void MontarTela()
    {
        // <- MUDOU: cabeçalho por modo
        var (titulo, subtitulo) = modo switch
        {
            ModoTela.Consulta => ("Consulta de Produtos", "Pesquise e filtre os produtos cadastrados"),
            ModoTela.Edicao => ("Editar produtos", "Selecione um produto na lista para alterar os dados"),
            _ => ("Produtos", "Cadastro de novos produtos")
        };

        var cabecalho = Tema.Cabecalho(titulo, subtitulo);

        if (modo == ModoTela.Consulta)
        {
            var btnNovoProduto = Tema.Botao("+ Novo produto", Tema.Sucesso, 690, 16, 180, 40);
            btnNovoProduto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovoProduto.Click += (_, _) =>
            {
                using var f = new FrmProdutos(ModoTela.Cadastro);
                f.ShowDialog(this);
                CarregarGrid();   // atualiza a lista ao voltar
            };
            cabecalho.Controls.Add(btnNovoProduto);
            btnNovoProduto.BringToFront();
        }

        Controls.Add(cabecalho);


        // CARTÃO DA LISTA

        cardLista = Tema.Cartao(20, 92, 860, 320);

        cardLista.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        // RÓTULOS DA PESQUISA E CATEGORIA

        cardLista.Controls.Add(
            Tema.Rotulo("Pesquisar por nome do produto", 15, 6)
        );

        cardLista.Controls.Add(
            Tema.Rotulo("Categoria", 370, 6)
        );

        // <- REMOVIDO: o segundo botão "+ Novo produto" que ficava aqui
        //    (já existe o do cabeçalho, estava duplicado)

        // CAMPOS DE FILTRO

        Tema.Campo(txtPesquisa, 15, 26, 340);

        Tema.Posicionar(cmbFiltroCategoria, 370, 26, 240);

        // GRID

        Tema.EstilizarGrid(grid);

        grid.Location = new Point(15, 62);
        grid.Size = new Size(830, 243);

        grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right |
            AnchorStyles.Bottom;

        // AVISO DE ESTOQUE

        cardLista.Controls.Add(
            Tema.Rotulo(
                "Em vermelho: estoque abaixo do mínimo",
                625,
                30
            )
        );

        cardLista.Controls.AddRange(new Control[]
        {
            txtPesquisa,
            cmbFiltroCategoria,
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
        cardForm.Controls.Add(Tema.Rotulo("Categoria *", 410, 10));

        cardForm.Controls.Add(Tema.Rotulo("Descrição", 15, 68));
        cardForm.Controls.Add(Tema.Rotulo("Código de barras", 410, 68));

        cardForm.Controls.Add(Tema.Rotulo("Preço (R$) *", 15, 126));
        cardForm.Controls.Add(Tema.Rotulo("Estoque inicial", 205, 126));
        cardForm.Controls.Add(Tema.Rotulo("Estoque mínimo", 395, 126));

        cardForm.Controls.Add(
            Tema.Rotulo(
                "* campos obrigatórios. Depois de cadastrado, o estoque só muda pela Movimentação.",
                15,
                180
            )
        );

        // CAMPOS

        Tema.Campo(txtNome, 15, 33, 380);
        Tema.Posicionar(cmbCategoria, 410, 33, 435);

        Tema.Campo(txtDescricao, 15, 91, 380);
        Tema.Campo(txtCodigoBarras, 410, 91, 435);

        Tema.Posicionar(nudPreco, 15, 149, 170);
        Tema.Posicionar(nudEstoque, 205, 149, 170);
        Tema.Posicionar(nudEstoqueMin, 395, 149, 170);

        btnFechar.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        // ADICIONAR CONTROLES

        cardForm.Controls.AddRange(new Control[]
        {
            txtNome,
            cmbCategoria,
            txtDescricao,
            txtCodigoBarras,
            nudPreco,
            nudEstoque,
            nudEstoqueMin,
            btnNovo,
            btnSalvar,
            btnExcluir,
            btnFechar
        });

        Controls.Add(cardForm);

        // EVENTOS

        txtPesquisa.TextChanged += (_, _) => CarregarGrid();

        cmbFiltroCategoria.SelectedIndexChanged +=
            (_, _) => CarregarGrid();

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
            int categoriaId =
                cmbFiltroCategoria.SelectedItem is Categoria cat
                    ? cat.Id
                    : 0;

            grid.AutoGenerateColumns = true;
            grid.DataSource = null;

            grid.DataSource =
                ListarProdutos(txtPesquisa.Text.Trim(), categoriaId);

            if (grid.Columns["Id"] is { } colId)
            {
                colId.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;

                colId.Width = 50;
            }

            if (grid.Columns["CategoriaId"] is { } colCatId)
                colCatId.Visible = false;

            if (grid.Columns["CategoriaNome"] is { } colCat)
                colCat.HeaderText = "Categoria";

            if (grid.Columns["Descricao"] is { } colDesc)
                colDesc.HeaderText = "Descrição";

            if (grid.Columns["CodigoBarras"] is { } colCodigo)
                colCodigo.HeaderText = "Código de barras";

            if (grid.Columns["EstoqueMinimo"] is { } colMin)
                colMin.HeaderText = "Estoque mín.";

            if (grid.Columns["Preco"] is { } colPreco)
            {
                colPreco.HeaderText = "Preço";
                colPreco.DefaultCellStyle.Format = "C2";
            }

            grid.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar produtos: " + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ---------- FORMATAÇÃO DO ESTOQUE ----------

    private void Grid_CellFormatting(
        object? sender,
        DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (
            grid.Rows[e.RowIndex].DataBoundItem is Produto p &&
            p.Estoque <= p.EstoqueMinimo
        )
        {
            e.CellStyle.ForeColor = Tema.Perigo;
        }
    }

    // ---------- SELECIONAR PRODUTO ----------

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0 ||
            grid.SelectedRows[0].DataBoundItem is not Produto p)
        {
            produtoAtual = null;
            btnExcluir.Enabled = false;
            if (modo == ModoTela.Edicao) btnSalvar.Enabled = false;
            return;
        }

        produtoAtual = p;
        btnExcluir.Enabled = true;

        if (modo == ModoTela.Cadastro)
            return;

        txtNome.Text = p.Nome;
        txtDescricao.Text = p.Descricao;
        txtCodigoBarras.Text = p.CodigoBarras;

        cmbCategoria.SelectedItem =
            categorias.FirstOrDefault(c => c.Id == p.CategoriaId);

        nudPreco.Value = p.Preco;
        nudEstoque.Value = p.Estoque;
        nudEstoqueMin.Value = p.EstoqueMinimo;

        nudEstoque.Enabled = false;

        btnSalvar.Enabled = true;
    }

    // ---------- LIMPAR CAMPOS ----------

    private void LimparCampos()
    {
        produtoAtual = null;

        txtNome.Clear();
        txtDescricao.Clear();
        txtCodigoBarras.Clear();

        cmbCategoria.SelectedIndex = -1;

        nudPreco.Value = 0;
        nudEstoque.Value = 0;
        nudEstoqueMin.Value = 0;

        // <- MUDOU: na edição o estoque nunca é alterado por aqui
        nudEstoque.Enabled = modo != ModoTela.Edicao;

        grid.ClearSelection();

        btnSalvar.Enabled = modo != ModoTela.Edicao;   // <- NOVO
        btnExcluir.Enabled = false;

        txtNome.Focus();
    }

    // ---------- VALIDAÇÃO ----------

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text))
        {
            Aviso("Informe o nome do produto.", txtNome);
            return false;
        }

        if (cmbCategoria.SelectedItem is not Categoria)
        {
            Aviso("Selecione a categoria.", cmbCategoria);
            return false;
        }

        if (nudPreco.Value <= 0)
        {
            Aviso("Informe um preço maior que zero.", nudPreco);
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

    // ---------- SALVAR PRODUTO ----------

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        // <- NOVO: na edição, só salva se tiver produto selecionado
        if (modo == ModoTela.Edicao && produtoAtual == null)
        {
            MessageBox.Show(
                "Selecione um produto na lista para editar.",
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
            var cat = (Categoria)cmbCategoria.SelectedItem!;

            // <- MUDOU: edição usa o selecionado; cadastro sempre cria novo
            var p = modo == ModoTela.Edicao ? produtoAtual! : new Produto();

            p.Nome = txtNome.Text.Trim();
            p.Descricao = txtDescricao.Text.Trim();
            p.CodigoBarras = txtCodigoBarras.Text.Trim();

            p.CategoriaId = cat.Id;
            p.CategoriaNome = cat.Nome;

            p.Preco = nudPreco.Value;
            p.EstoqueMinimo = (int)nudEstoqueMin.Value;

            // <- MUDOU: estoque inicial só no cadastro
            if (modo != ModoTela.Edicao)
                p.Estoque = (int)nudEstoque.Value;

            SalvarProduto(p);

            MessageBox.Show(
                "Produto salvo com sucesso!",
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

    // ---------- EXCLUIR PRODUTO ----------

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (produtoAtual == null)
            return;

        var resp = MessageBox.Show(
            $"Excluir o produto '{produtoAtual.Nome}'?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (resp != DialogResult.Yes)
            return;

        try
        {
            ExcluirProduto(produtoAtual.Id);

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

    private static List<Categoria> ListarCategorias()
    {
        return FrmCategorias.ListarCategorias("");
    }

    internal static List<Produto> ListarProdutos(
        string filtro,
        int categoriaId)
    {
        var dao = new ProdutoDAO(ConexaoMySQL.ConnectionString);

        return dao.Listar(filtro, categoriaId);
    }

    private void SalvarProduto(Produto produto)
    {
        if (produto.Id == 0)
            dao.Inserir(produto);
        else
            dao.Atualizar(produto);
    }

    private void ExcluirProduto(int id)
    {
        dao.Excluir(id);
    }


    // <- renomeado: só vale para o modo Consulta
    private void AplicarModoConsulta()
    {
        if (modo != ModoTela.Consulta)
            return;

        // Esconde o formulário de edição
        cardForm.Visible = false;

        // A lista ocupa o espaço que sobrou (a grade acompanha por causa do Anchor)
        cardLista.Height = ClientSize.Height - cardLista.Top - 20;

        // Só leitura
        grid.ReadOnly = true;
        grid.MultiSelect = false;
    }
}
}
