# 📚 Sistema de Papelaria (Papelaria Casa Bella)

Sistema desktop para gerenciamento de uma papelaria, reunindo vendas, compras, estoque, cadastros e relatórios em uma única aplicação.

Desenvolvido em **C#**, **Windows Forms** e **MySQL**, com o código organizado em camadas (Model, DAO, Forms).

---

## 📑 Sumário

- [Funcionalidades](#-funcionalidades)
- [Tecnologias](#-tecnologias)
- [Arquitetura](#-arquitetura)
- [Banco de dados](#-banco-de-dados)
- [Estrutura do projeto](#-estrutura-do-projeto)
- [Pré-requisitos](#-pré-requisitos)
- [Como executar](#-como-executar)
- [Primeiro acesso](#-primeiro-acesso)
- [Equipe](#-equipe)

---

## ⚙️ Funcionalidades

**Autenticação e perfis**
- Login por e-mail e senha, com opção de mostrar/ocultar a senha.
- Três perfis de usuário: `ADMIN`, `VENDEDOR` e `ESTOQUISTA`.
- Senhas armazenadas com hash **PBKDF2 (SHA-256, 210.000 iterações, salt aleatório)**.

**Dashboard**
- Visão geral com os principais números da papelaria e últimas vendas.
- Atualização automática dos indicadores.

**Vendas**
- Nova venda com carrinho de produtos.
- Formas de pagamento: dinheiro, PIX, cartão de crédito e cartão de débito (com parcelamento).
- Aplicação de promoções ativas.
- Histórico de vendas com filtros.
- Relatório de vendas (por forma de pagamento e produtos mais vendidos).

**Compras**
- Criação de pedidos de compra para fornecedores.
- Acompanhamento de pedidos (`PENDENTE`, `RECEBIDO`, `CANCELADO`) e registro do recebimento das mercadorias.

**Estoque**
- Consulta de estoque.
- Entradas e saídas de produtos, com histórico de movimentações (motivo, usuário, estoque após a movimentação).
- Estoque mínimo por produto e tela de estoque baixo.

**Cadastros**
- Clientes, produtos, categorias, fornecedores, usuários e promoções.
- Edição e exclusão de cadastros pelo menu **Alterar**.

---

## 🛠️ Tecnologias

| Categoria | Tecnologia |
|---|---|
| Linguagem | C# |
| Plataforma | .NET 10 (`net10.0-windows`) |
| Interface | Windows Forms |
| Banco de dados | MySQL |
| Driver MySQL | MySqlConnector (o projeto também referencia o MySql.Data) |
| Versionamento | Git e GitHub |

---

## 🏗️ Arquitetura

O projeto usa Programação Orientada a Objetos e separa as responsabilidades em camadas:

| Camada | Pasta | Responsabilidade |
|---|---|---|
| Model | `Model/` | Entidades do sistema (Produto, Venda, Cliente etc.) |
| DAO | `dao/` | Acesso ao banco de dados e persistência |
| Forms | `Forms/` | Telas e interação com o usuário |
| Conexão | `ConexaoMySql/` | Configuração e criação da conexão com o MySQL |
| Util | `Util/` | Tema visual compartilhado e sessão do usuário logado |

**Boas práticas adotadas**
- Consultas SQL parametrizadas (prevenção de SQL Injection).
- Integridade referencial com chaves primárias e estrangeiras.
- Restrições `CHECK` no banco (preços, quantidades e descontos não negativos).
- Tema visual centralizado em `Util/Util.cs` (cores, fontes e componentes reutilizáveis).

---

## 🗄️ Banco de dados

O script `papelaria_db.sql` cria o banco `papelaria_db` com **12 tabelas**:

| Tabela | Descrição |
|---|---|
| `Usuarios` | Usuários, perfil de acesso e hash da senha |
| `Clientes` | Dados e contato dos clientes |
| `Categorias` | Categorias dos produtos |
| `Fornecedores` | Dados dos fornecedores |
| `Produtos` | Produtos, preço de venda e código de barras |
| `Estoque` | Quantidade atual e mínima de cada produto |
| `MovimentacoesEstoque` | Histórico de entradas e saídas |
| `Vendas` | Vendas realizadas (pagamento, parcelas, promoção aplicada) |
| `ItensVenda` | Itens de cada venda |
| `PedidosCompra` | Pedidos de compra feitos aos fornecedores |
| `ItensPedidoCompra` | Itens de cada pedido de compra |
| `Promocoes` | Campanhas promocionais com percentual e período |

O script também insere dados de exemplo (clientes, categorias, fornecedores, produtos, estoque, vendas, pedidos e promoções) para facilitar os testes.

---

## 📁 Estrutura do projeto

```text
Sistema-de-Papelaria/
├── papelaria_db.sql              # Script do banco (tabelas + dados de exemplo)
├── README.md
└── Papelaria/
    ├── Papelaria.csproj
    ├── Program.cs                # Ponto de entrada (abre a tela de login)
    ├── CasaBella_Login_Fundo.png # Imagem de fundo do login
    ├── FrmRelatorioVendas.cs
    ├── ConexaoMySql/
    │   └── ConexaoMYSql.cs       # String de conexão
    ├── Model/                    # Entidades
    ├── dao/                      # Acesso a dados
    ├── Forms/                    # Telas (login, principal, vendas, estoque...)
    └── Util/
        ├── Util.cs               # Tema visual
        └── Sessao.cs             # Usuário logado
```

---

## 📋 Pré-requisitos

- Windows (Windows Forms só roda no Windows).
- [.NET SDK 10](https://dotnet.microsoft.com/download) (o projeto usa `net10.0-windows`).
- Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET**.
- MySQL Server 8.0+ e MySQL Workbench (ou outro cliente MySQL).
- Git.

---

## 🚀 Como executar

### 1. Clonar o repositório

```bash
git clone https://github.com/<seu-usuario>/Sistema-de-Papelaria.git
cd Sistema-de-Papelaria
```

> Troque `<seu-usuario>` pelo endereço real do repositório.

### 2. Criar o banco de dados

1. Abra o MySQL Workbench e conecte-se ao seu servidor.
2. Abra o arquivo `papelaria_db.sql` e execute o script inteiro.

> ⚠️ Na primeira linha do script, o comando `CREATE DATABASE papelaria_db` está **sem ponto e vírgula** no final. Se der erro ao executar, adicione o `;` (`CREATE DATABASE papelaria_db;`) e rode novamente.

### 3. Configurar a conexão

Abra `Papelaria/ConexaoMySql/ConexaoMYSql.cs` e ajuste a string de conexão para o seu ambiente:

```csharp
private static string connectionString =
    "Server=localhost;Port=3306;Database=papelaria_db;User ID=root;Password=SUA_SENHA;";
```

> Não envie sua senha real para o GitHub.

### 4. Rodar a aplicação

**Pelo Visual Studio:** abra a pasta `Papelaria/` (projeto `Papelaria.csproj`), defina-o como projeto de inicialização e pressione **F5**.

**Pelo terminal:**

```bash
cd Papelaria
dotnet run
```

Os pacotes NuGet (MySqlConnector e MySql.Data) são restaurados automaticamente.

---

## 🔐 Primeiro acesso

O login é feito com **e-mail** e senha. O script cria um usuário administrador:

| Perfil | E-mail |
|---|---|
| Administrador | `admin@papelaria.com` |

> A senha do administrador é definida pelo hash que está no script. Os demais usuários de exemplo (Guilherme Cosme, Patricia Kaiane e Guilherme Francisquini) têm hashes de teste fictícios e **não conseguem fazer login** até que a senha seja redefinida.

---

## 👨‍💻 Equipe

| Integrante | RA |
|---|---|
| Alana Rafaela Nunes Gabriel Ribeiro | 922109484 |
| Christhian Kauã Ferreira da Silva | 924201643 |
| Elenice Severina Alexandre Santos | 923112987 |
| Gabriel de Souza | 924103549 |
| Guilherme Cosme Da Silva | 924205054 |
| Guilherme Francisquin | 924204125 |
| Gustavo Henrique Campos Palermo Hitzschky | 924103454 |
| Juan Carlos Leite Furquim de Camargo | 924204180 |
| Leonardo Barreto de Sousa Troguilho | 923101867 |
| Patricia Kaiane Fernandes Farias | 924205009 |

---

Projeto acadêmico desenvolvido para a prática de POO, arquitetura em camadas, banco de dados relacional e interfaces gráficas em C#.
