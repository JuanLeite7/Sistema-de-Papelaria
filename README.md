# 📚 PapelariaControl — Papelaria Casa Bella

Sistema desktop para gerenciamento de uma papelaria, reunindo vendas, compras, estoque, cadastros e relatórios em uma única aplicação.

**C# · .NET 10 · Windows Forms · MySQL**

Projeto acadêmico desenvolvido para a prática de POO, arquitetura em camadas, banco de dados relacional e interfaces gráficas.

## Sumário

1. [Sobre o projeto](#1-sobre-o-projeto)
2. [Descrição da aplicação](#2-descrição-da-aplicação)
3. [Objetivos do sistema](#3-objetivos-do-sistema)
4. [Tecnologias utilizadas](#4-tecnologias-utilizadas)
5. [Funcionalidades principais](#5-funcionalidades-principais)
6. [Integrantes da equipe](#6-integrantes-da-equipe)
7. [Modelo do banco de dados](#7-modelo-do-banco-de-dados)
8. [Estrutura de pastas do projeto](#8-estrutura-de-pastas-do-projeto)
9. [Instalação](#9-instalação)
10. [Criação do banco de dados](#10-criação-do-banco-de-dados)
11. [Execução do sistema](#11-execução-do-sistema)
12. [Capturas de tela](#12-capturas-de-tela)
13. [Conclusão](#13-conclusão)

---

## 1. Sobre o projeto

O PapelariaControl foi desenvolvido para auxiliar na organização de uma papelaria que comercializa materiais escolares, itens para escritório, livros, produtos de informática, impressoras e outros materiais. A proposta é centralizar as informações e facilitar as atividades diárias dos funcionários.

---

## 2. Descrição da aplicação

A aplicação foi desenvolvida em C# com Windows Forms e integrada ao banco de dados MySQL. Possui módulos de autenticação, cadastros, vendas, compras, estoque, promoções e relatórios, acessados por uma interface gráfica desktop.

---

## 3. Objetivos do sistema

- Centralizar os cadastros e informações da papelaria.
- Facilitar o registro de vendas e pedidos de compra.
- Auxiliar no controle de estoque e na identificação de produtos com quantidade baixa.
- Disponibilizar consultas e relatórios.
- Aplicar conceitos de POO, arquitetura em camadas e banco de dados relacional.

### Arquitetura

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
- Uso de transações SQL em operações críticas de venda.

---

## 4. Tecnologias utilizadas

| Categoria | Tecnologia |
|---|---|
| Linguagem | C# |
| Plataforma | .NET 10 (`net10.0-windows`) |
| Interface | Windows Forms |
| Banco de dados | MySQL |
| Driver MySQL | MySqlConnector e MySql.Data |
| Versionamento | Git e GitHub |
| Ambiente de desenvolvimento | Visual Studio compatível com .NET 10 |
| Modelagem e administração | MySQL Workbench |

---

## 5. Funcionalidades principais

**Autenticação e perfis**
- Login por e-mail e senha, com opção de mostrar/ocultar a senha.
- Três perfis de usuário: `ADMIN`, `VENDEDOR` e `ESTOQUISTA`.
- Senhas armazenadas com hash **PBKDF2 (SHA-256, 210.000 iterações, salt aleatório)**.

**Dashboard**
- Visão geral com os principais números da papelaria e últimas vendas.
- Atualização automática dos indicadores.

**Vendas**
- Nova venda com carrinho de produtos.
- Formas de pagamento: dinheiro, PIX, cartão de crédito e cartão de débito.
- Parcelamento de 1 a 10 vezes no cartão de crédito.
- Seleção de promoções ativas e aplicação de descontos.
- Histórico de vendas com filtros.
- Relatório de vendas (por forma de pagamento e produtos mais vendidos), com exportação CSV para abertura no Excel.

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

## 6. Integrantes da equipe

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

## 7. Modelo do banco de dados

### 7.1. Descrição das 12 tabelas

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
| `Vendas` | Vendas realizadas (pagamento, parcelas e referência opcional à promoção) |
| `ItensVenda` | Itens de cada venda |
| `PedidosCompra` | Pedidos de compra feitos aos fornecedores |
| `ItensPedidoCompra` | Itens de cada pedido de compra |
| `Promocoes` | Campanhas promocionais com percentual e período |

O script também insere dados de exemplo (clientes, categorias, fornecedores, produtos, estoque, vendas, pedidos e promoções) para facilitar os testes.

### 7.2. Relacionamentos entre as tabelas

| Tabela principal | Tabela relacionada | Cardinalidade (regra de negócio) | Descrição |
|---|---|---|---|
| Categorias | Produtos | 1:N | Uma categoria pode conter vários produtos. |
| Produtos | Estoque | 1:1 | Cada produto deve ter um registro de estoque. |
| Clientes | Vendas | 1:N | Um cliente pode realizar várias compras. |
| Usuarios | Vendas | 1:N | Um usuário pode registrar várias vendas. |
| Vendas | ItensVenda | 1:N | Uma venda pode conter vários itens. |
| Produtos | ItensVenda | 1:N | Um produto pode aparecer em vários itens de venda. |
| Fornecedores | PedidosCompra | 1:N | Um fornecedor pode receber vários pedidos. |
| Usuarios | PedidosCompra | 1:N | Um usuário pode solicitar vários pedidos. |
| PedidosCompra | ItensPedidoCompra | 1:N | Um pedido pode conter vários itens. |
| Produtos | ItensPedidoCompra | 1:N | Um produto pode aparecer em vários itens de compra. |
| Promocoes | Vendas | 1:N | Uma promoção pode ser relacionada a várias vendas. |
| Produtos | MovimentacoesEstoque | 1:N | Um produto pode possuir várias movimentações. |
| Usuarios | MovimentacoesEstoque | 1:N | Um usuário pode registrar várias movimentações. |
| PedidosCompra | MovimentacoesEstoque | 1:N | Um pedido pode originar várias movimentações. |

Os relacionamentos N:N entre vendas e produtos e entre pedidos de compra e produtos são representados pelas tabelas associativas `ItensVenda` e `ItensPedidoCompra`, respectivamente. As chaves primárias (PK) identificam os registros e as chaves estrangeiras (FK) estabelecem os vínculos entre as tabelas. A identificação do cliente e da promoção em uma venda, assim como o pedido de origem de uma movimentação, são opcionais no SQL.

> **Nota de modelagem:** Produtos–Estoque é 1:1 na regra de negócio solicitada. O SQL atual garante no máximo um registro de estoque por produto (`UNIQUE`), mas não obriga a existência desse registro para todo produto. O MER fornecido, portanto, mostra `0..1` nessa extremidade.

![Tabela de relacionamentos](docs/imagens/relacionamentos.png)

### 7.3. Modelo Entidade-Relacionamento (MER)

O MER apresenta a estrutura conceitual do banco de dados, identificando as entidades, os atributos, os identificadores, os relacionamentos e as cardinalidades. A modelagem facilita a organização das informações e a criação do modelo físico.

![Modelo Entidade-Relacionamento](docs/imagens/mer.png)

*Figura 1 — Modelo Entidade-Relacionamento do PapelariaControl. Fonte: elaborado pelos integrantes do grupo (2026).*

### 7.4. Diagrama Entidade-Relacionamento (DER)

O DER apresenta a estrutura do banco de dados, demonstrando tabelas, campos, chaves primárias e estrangeiras e relacionamentos. O modelo físico complementa essa representação com os tipos de dados e restrições utilizados no MySQL.

**Espaço reservado para o DER atualizado do grupo.**

<!-- Após adicionar docs/imagens/der.png, remova o comentário abaixo para exibir a imagem. -->
<!-- ![Diagrama Entidade-Relacionamento](docs/imagens/der.png) -->

---

## 8. Estrutura de pastas do projeto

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

A pasta `docs/imagens/` acompanha este README e contém o MER e a tabela de relacionamentos.

---

## 9. Instalação

- Windows (Windows Forms só roda no Windows).
- [.NET SDK 10](https://dotnet.microsoft.com/download) (o projeto usa `net10.0-windows`).
- Visual Studio compatível com .NET 10, com a carga de trabalho **Desenvolvimento para desktop com .NET**.
- MySQL Server 8.0+ e MySQL Workbench (ou outro cliente MySQL).
- Git.

### Clonar o repositório

```bash
git clone https://github.com/JuanLeite7/Sistema-de-Papelaria.git
cd Sistema-de-Papelaria
```

Se o endereço mudou, utilize a URL exibida no botão Code do GitHub.

---

## 10. Criação do banco de dados

1. Abra o MySQL Workbench e conecte-se ao seu servidor.
2. Abra o arquivo `papelaria_db.sql` e execute o script inteiro, incluindo os comandos `ALTER TABLE` ao final, em um banco novo de teste.

> ⚠️ Na primeira linha do script, o comando `CREATE DATABASE papelaria_db` está **sem ponto e vírgula** no final. Antes de executar, adicione o `;` (`CREATE DATABASE papelaria_db;`) e rode novamente.

### 3. Configurar a conexão

Abra `Papelaria/ConexaoMySql/ConexaoMYSql.cs` e ajuste a string de conexão para o seu ambiente:

```csharp
private static string connectionString =
    "Server=localhost;Port=3306;Database=papelaria_db;User ID=root;Password=SUA_SENHA;";
```

> Não envie sua senha real para o GitHub.

---

## 11. Execução do sistema

**Pelo Visual Studio:** abra a pasta `Papelaria/` (projeto `Papelaria.csproj`), defina-o como projeto de inicialização e pressione **F5**.

**Pelo terminal:**

```bash
cd Papelaria
dotnet restore
dotnet run
```

Os pacotes NuGet (MySqlConnector e MySql.Data) são restaurados automaticamente.

### Primeiro acesso

O login é feito com **e-mail** e senha. O script cria um usuário administrador:

| Perfil | E-mail |
|---|---|
| Administrador | `admin@papelaria.com` |

> Utilize a senha de teste definida pela equipe; o script contém apenas seu hash. Os demais usuários de exemplo (Guilherme Cosme, Patricia Kaiane e Guilherme Francisquini) têm hashes de teste fictícios e **não conseguem fazer login** até que a senha seja redefinida.

### Pontos de revisão

- O SQL atual aceita os status de venda `CONCLUIDA` e `CANCELADA`, mas o código também prevê `PENDENTE`. É necessário compatibilizar essas definições para utilizar vendas pendentes.
- A coluna `id_promocao` existe no SQL, mas a gravação da referência no DAO de vendas precisa ser revisada.
- As funcionalidades foram descritas a partir do código e do script. A execução e os testes de integração não foram confirmados nesta revisão.

---

## 12. Capturas de tela

Adicione as capturas reais do sistema em `docs/imagens/` e remova os comentários correspondentes após incluir cada arquivo.

### Login

<!-- ![Login](docs/imagens/login.png) -->

### Dashboard / Menu principal

<!-- ![Dashboard / Menu principal](docs/imagens/dashboard.png) -->

### Cadastro de clientes

<!-- ![Cadastro de clientes](docs/imagens/clientes.png) -->

### Cadastro de produtos

<!-- ![Cadastro de produtos](docs/imagens/produtos.png) -->

### Controle de estoque

<!-- ![Controle de estoque](docs/imagens/estoque.png) -->

### Nova venda

<!-- ![Nova venda](docs/imagens/vendas.png) -->

### Pedidos de compra

<!-- ![Pedidos de compra](docs/imagens/compras.png) -->

### Promoções

<!-- ![Promoções](docs/imagens/promocoes.png) -->

### Relatório de vendas

<!-- ![Relatório de vendas](docs/imagens/relatorios.png) -->

---

## 13. Conclusão

O desenvolvimento do PapelariaControl teve como objetivo criar um sistema que facilite o gerenciamento de uma papelaria, reunindo em uma única aplicação os cadastros, as vendas, o controle de estoque, os pedidos de compra, as promoções e os relatórios.

Durante o desenvolvimento do projeto, foram colocados em prática os conhecimentos adquiridos ao longo da disciplina, como programação orientada a objetos, desenvolvimento de interfaces com C# Windows Forms, modelagem de banco de dados, MySQL e integração entre a aplicação e o banco de dados.

A elaboração do MER e do DER foi fundamental para organizar as informações, definir os relacionamentos entre as tabelas e contribuir para a integridade dos dados do sistema.

Além dos conhecimentos técnicos, o projeto proporcionou uma experiência de trabalho em equipe, divisão de tarefas, organização e resolução de problemas, utilizando o GitHub como ferramenta de colaboração.

Por fim, o PapelariaControl representa uma solução para auxiliar nas atividades diárias de uma papelaria, buscando tornar seus processos mais organizados, práticos e eficientes. O sistema também permite futuras melhorias e a implementação de novas funcionalidades, conforme as necessidades do estabelecimento.

---

Projeto acadêmico — 2026.
