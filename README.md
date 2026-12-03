Sistema de Gerenciamento de Papelaria — PapelariaControl
Modelo completo de documentação técnica para o arquivo README.md. Prontamente estruturado para edição e integração com o GitHub.


1. Sobre o Projeto
O PapelariaControl é um sistema desktop comercial robusto projetado para centralizar e automatizar o gerenciamento completo de uma papelaria moderna. A aplicação atende às demandas operacionais de estabelecimentos que comercializam materiais escolares, suprimentos para escritório, periféricos de informática, livros, cadernos, instrumentos de escrita, impressoras, cartuchos e insumos diversos.


2. Descrição da Aplicação
Desenvolvido em C# (Windows Forms) e integrado ao banco de dados relacional MySQL, o sistema oferece uma interface amigável e de alta performance. Ele é estruturado para suportar o fluxo diário de transações de venda, controle rigoroso de estoque em tempo real, cadastramentos operacionais e geração de relatórios estratégicos para tomada de decisão.


3. Objetivos do Sistema
Centralização Operacional: Automatizar o fluxo de caixa, gestão de vendas, controle de estoque, cadastros de clientes, fornecedores e controle de acesso por usuários.
Arquitetura Escalável: Aplicação rigorosa de Programação Orientada a Objetos (POO) e padrão arquitetural em camadas:
Model: Representação dos objetos de negócio e validações.
DAO (Data Access Object): Camada exclusiva para persistência de dados.
Forms (View): Interface gráfica com o usuário via Windows Forms.
Connection / Utils: Gestão centralizada da conexão com o banco e utilitários.
Segurança e Integridade de Dados:
Uso integral de comandos SQL parametrizados (Prepared Statements) para prevenção contra SQL Injection.
Aplicação de transações SQL (ACID) em operações críticas (ex.: finalização de venda com baixa simultânea de estoque e gravação de itens).
Modelagem relacional normalizada atendendo às formas normais (1FN, 2FN e 3FN).


4. Tecnologias Utilizadas
Categoria
Tecnologia / Ferramenta
Linguagem de Programação
C# (.NET Framework / .NET Core)
Interface Gráfica
Windows Forms (WinForms)
Banco de Dados
MySQL Server 8.0+
Driver de Conexão
MySQL Connector/NET (MySql.Data)
Controle de Versão
Git / GitHub
Modelagem de Dados
MySQL Workbench / dbdiagram.io



5. Funcionalidades Principais
Autenticação e Controle de Acesso: Tela de login segura com validação de credenciais e níveis de permissão (Administrador / Operador).
Gestão de Cadastros (CRUDs Completos):
Cadastro de Usuários (com criptografia de senha).
Cadastro de Clientes (dados pessoais, contato e endereço).
Cadastro de Produtos (código de barras, preço de custo, preço de venda, estoque mínimo).
Cadastro de Categorias e Unidades de Medida.
Cadastro de Fornecedores.
Controle de Estoque Avançado:
Movimentação de entrada e saída.
Alertas automáticos de estoque baixo (baseados no limite mínimo configurado).
Histórico de movimentações.
Módulo de Ponto de Venda (PDV):
Pesquisa rápida de produtos por código ou nome.
Cálculo automático de subtotal, descontos e troco.
Baixa automática e atômica no estoque via Transação SQL.
Consultas e Relatórios:
Filtros dinâmicos por categoria, período e fornecedor.
Histórico detalhado de vendas e emissão de comprovantes não fiscais.
Dashboard / Menu Principal: Visão geral com indicadores de vendas diárias, atalhos rápidos e alertas do sistema.


6. Integrantes da Equipe
A tabela abaixo lista os integrantes responsáveis pelo desenvolvimento do projeto:


Nome Completo
Matrícula / RA
Alana Rafaela Nunes Gabriel Ribeiro
922109484
Christhian Kauã Ferreira da Silva
924201643
Elenice Severina Alexandre Santos
923112987
Gabriel de Souza
924103549
Guilherme Cosme Da Silva
924205054
Guilherme Francisquin
924204125
Gustavo Henrique Campos Palermo Hitzschky
924103454
Juan Carlos Leite Furquim de Camargo
924204180
Leonardo Barreto de Sousa Troguilho
923101867
Patricia Kaiane Fernandes Farias
924205009



7. Modelo do Banco de Dados
O banco de dados relacional foi modelado em MySQL mantendo a integridade referencial através de chaves primárias (PK) e chaves estrangeiras (FK), estruturado nas formas normais (1FN, 2FN e 3FN). O modelo contempla as 11 entidades essenciais para a operação da papelaria:
Usuarios: Armazena credenciais de acesso, nível de permissão (Admin/Operador) e hash de senha.
Clientes: Cadastro completo de clientes (CPF/CNPJ, nome, telefone, e-mail e endereço).
Produtos: Informações detalhadas dos itens (código de barras, descrição, preço de custo, preço de venda, estoque mínimo).
Categorias: Classificação dos produtos (ex.: Escolar, Escritório, Informática, Livros, Impressoras e Insumos).
Fornecedores: Registro de fornecedores e parceiros comerciais.
Vendas: Cabeçalho da transação de venda (data, cliente, usuário/operador, valor total, desconto e forma de pagamento).
ItensVenda: Tabela associativa resolvendo a relação N:N entre Vendas e Produtos (quantidade, preço unitário e subtotal).
PedidosCompra: Registro de ordens de compra efetuadas aos fornecedores.
ItensPedidoCompra: Tabela associativa resolvendo a relação N:N entre PedidoCompra e Produtos.
Estoque: Registro detalhado e histórico de movimentações (entradas, saídas e ajustes de saldo).
Promocoes: Gestão de campanhas promocionais e descontos vinculados aos produtos (relação N:N via tabela associativa de itens em promoção).




Para mais detalhes, consulte o arquivo PDF de modelagem e o script SQL disponíveis na pasta de documentação do repositório.

[Inserir aqui o diagrama do MER / Modelo Físico]


8. Estrutura de Pastas do Projeto
Abaixo está a representação da organização do repositório e da solução C# em camadas:

PapelariaControl/
│
├── src/
│   ├── PapelariaControl.sln
│   └── PapelariaControl/
│       ├── Connection/
│       │   └── ConnectionFactory.cs       # Gerenciamento de conexão MySQL
│       ├── Model/
│       │   ├── Cliente.cs
│       │   ├── Produto.cs
│       │   ├── Venda.cs
│       │   └── Usuario.cs
│       ├── DAO/
│       │   ├── ClienteDAO.cs              # Persistência e CRUD de Clientes
│       │   ├── ProdutoDAO.cs              # Persistência e CRUD de Produtos
│       │   └── VendaDAO.cs                # Transações de venda e estoque
│       └── Forms/
│           ├── FrmLogin.cs                # Tela de Login
│           ├── FrmMenu.cs                 # Dashboard / Menu Principal
│           ├── FrmProdutos.cs             # CRUD de Produtos
│           └── FrmVendas.cs               # Frente de Caixa / PDV
│
├── database/
│   ├── script_schema_papelaria.sql        # Script de criação do Banco de Dados
│   └── script_carga_inicial.sql           # Script com massa de dados para testes
│
└── docs/
    ├── modelo_er_papelaria.pdf            # Documentação e Diagrama MER
    └── manual_usuario.pdf                 # Guia de operação do sistema


9. Passo a Passo para Instalação
Pré-requisitos
Antes de iniciar, certifique-se de ter as seguintes ferramentas instaladas em seu ambiente:
Visual Studio 2022 (com a carga de trabalho "Desenvolvimento para desktop com .NET").
.NET Framework 4.8 ou .NET 6.0/8.0 SDK.
MySQL Server 8.0+ em execução local ou remota.
MySQL Workbench para administração do banco de dados.
Git para clonagem do repositório.

Clonando o Repositório
Abra o terminal ou Git Bash e execute o comando:

git clone https://github.com/usuario/PapelariaControl.git
cd PapelariaControl

Restauração de Dependências
As dependências do projeto (como o pacote NuGet MySql.Data) serão restauradas automaticamente ao abrir e compilar a solução no Visual Studio.


10. Passo a Passo para Criação do Banco de Dados
Passo 1: Abra o MySQL Workbench e conecte-se à sua instância local do MySQL.
Passo 2: Abra o arquivo de script localizado em database/script_schema_papelaria.sql.
Passo 3: Execute todo o script para criar o schema db_papelaria, todas as 11 tabelas, chaves primárias, chaves estrangeiras e restrições de integridade.
Passo 4: Execute o script complementar em database/script_carga_inicial.sql para popular o banco com a massa de dados de teste (usuários padrão, categorias, produtos e clientes).
Passo 5: Ajuste a string de conexão no arquivo Connection/ConnectionFactory.cs informando seu usuário e senha do MySQL:

string connectionString = "server=localhost;port=3306;database=db_papelaria;uid=root;pwd=sua_senha_aqui;";


11. Passo a Passo para Execução
Passo 1: Abra o arquivo de solução src/PapelariaControl.sln no Visual Studio 2022.
Passo 2: No Gerenciador de Soluções, clique com o botão direito no projeto PapelariaControl e selecione Definir como Projeto de Inicialização.
Passo 3: Pressione F5 ou clique no botão Iniciar (Start) para compilar e executar a aplicação.
Passo 4: Na tela de login, utilize as credenciais padrão carregadas pela massa de teste:
Usuário Admin: admin | Senha: admin123
Usuário Operador: operador | Senha: user123


12. Screenshots do Sistema
Espaços reservados para inserção das capturas de tela das principais interfaces do sistema:

Tela de Login
[Inserir aqui o screenshot da Tela de Login]

Dashboard / Menu Principal
[Inserir aqui o screenshot do Dashboard / Menu Principal]

Telas de Cadastro (CRUD)
[Inserir aqui o screenshot da Tela de Cadastro de Produtos / Clientes]

Controle de Estoque
[Inserir aqui o screenshot da Tela de Controle de Estoque]

Tela de Vendas (PDV)
[Inserir aqui o screenshot da Tela de Vendas / Frente de Caixa]
