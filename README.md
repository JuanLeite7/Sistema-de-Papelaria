📚 PapelariaControl

Sistema de Gerenciamento de Papelaria

O PapelariaControl é um sistema desktop desenvolvido para facilitar e automatizar o gerenciamento de uma papelaria, reunindo em uma única aplicação funcionalidades de controle de estoque, vendas, cadastros, gerenciamento de usuários e relatórios.

O projeto foi desenvolvido utilizando C#, Windows Forms e MySQL, com uma arquitetura organizada em camadas e foco na organização, segurança e integridade dos dados.

📑 Sumário
Sobre o Projeto
Objetivos
Tecnologias Utilizadas
Funcionalidades
Arquitetura do Sistema
Modelo do Banco de Dados
Estrutura do Projeto
Pré-requisitos
Instalação
Configuração do Banco de Dados
Execução
Screenshots
Equipe
💻 Sobre o Projeto

O PapelariaControl foi desenvolvido para atender às necessidades operacionais de uma papelaria, permitindo o gerenciamento de diferentes tipos de produtos, como:

Materiais escolares;
Suprimentos para escritório;
Periféricos de informática;
Livros e cadernos;
Instrumentos de escrita;
Impressoras e cartuchos;
Outros materiais e insumos.

A aplicação centraliza as principais operações comerciais, proporcionando maior controle sobre as vendas, movimentações de estoque e informações administrativas.

🎯 Objetivos

O sistema tem como principais objetivos:

Automatizar os processos de gerenciamento de uma papelaria.
Centralizar o controle de produtos, clientes e fornecedores.
Facilitar o registro e acompanhamento das vendas.
Controlar entradas, saídas e níveis de estoque.
Gerenciar usuários e níveis de acesso.
Garantir a integridade e segurança das informações.
Disponibilizar informações para auxiliar na tomada de decisões.
🛠️ Tecnologias Utilizadas
Categoria	Tecnologia
Linguagem de programação	C#
Framework	.NET Framework / .NET
Interface gráfica	Windows Forms
Banco de dados	MySQL 8.0+
Conector de banco de dados	MySQL Connector/NET (MySql.Data)
IDE	Visual Studio 2022
Versionamento	Git e GitHub
Modelagem de dados	MySQL Workbench / dbdiagram.io
⚙️ Funcionalidades
🔐 Autenticação e Controle de Acesso
Login com validação de credenciais.
Gerenciamento de usuários.
Diferenciação entre Administrador e Operador.
Armazenamento de senhas utilizando hash.
👥 Gerenciamento de Cadastros
Cadastro, consulta, edição e exclusão de usuários.
Cadastro e gerenciamento de clientes.
Cadastro e gerenciamento de produtos.
Gerenciamento de categorias.
Cadastro de unidades de medida.
Cadastro e gerenciamento de fornecedores.
📦 Controle de Estoque
Registro de entradas e saídas de produtos.
Controle de quantidade disponível.
Configuração de estoque mínimo.
Alertas de estoque baixo.
Histórico de movimentações.
🛒 Ponto de Venda (PDV)
Pesquisa de produtos por nome ou código de barras.
Registro de vendas.
Cálculo automático de subtotais e valores totais.
Aplicação de descontos.
Cálculo de troco.
Atualização automática do estoque após a finalização da venda.
Registro dos itens vendidos.
📊 Consultas e Relatórios
Histórico de vendas.
Consulta de produtos.
Filtros por categoria, período e fornecedor.
Emissão de comprovantes não fiscais.
Acompanhamento de movimentações de estoque.
🏠 Dashboard
Indicadores de vendas diárias.
Atalhos para funcionalidades principais.
Alertas de estoque.
Visão geral das operações do sistema.
🏗️ Arquitetura do Sistema

O projeto utiliza os princípios da Programação Orientada a Objetos (POO) e uma arquitetura organizada em camadas, separando as responsabilidades de cada parte da aplicação.

Camada	Responsabilidade
Model	Representação das entidades e regras de negócio.
DAO	Comunicação com o banco de dados e operações de persistência.
Forms	Interface gráfica e interação com o usuário.
Connection	Gerenciamento das conexões com o banco de dados.
Utils	Métodos auxiliares e funcionalidades compartilhadas.
Segurança e Integridade

O sistema considera boas práticas de desenvolvimento, incluindo:

Utilização de consultas SQL parametrizadas para prevenir SQL Injection.
Uso de transações SQL em operações críticas, como a finalização de vendas.
Integridade referencial por meio de chaves primárias e estrangeiras.
Organização e normalização do banco de dados, considerando as três primeiras formas normais (1FN, 2FN e 3FN).
🗄️ Modelo do Banco de Dados

O banco de dados utiliza o MySQL e contempla 11 entidades principais para o gerenciamento das operações da papelaria.

Entidade	Descrição
Usuarios	Armazena informações de acesso, permissões e hashes de senha.
Clientes	Armazena dados pessoais, documentos e informações de contato.
Produtos	Contém informações dos produtos, preços e estoque mínimo.
Categorias	Organiza os produtos por categorias.
Fornecedores	Armazena informações dos fornecedores.
Vendas	Registra as operações comerciais realizadas.
ItensVenda	Armazena os produtos e quantidades associados a cada venda.
PedidosCompra	Registra pedidos de compra realizados aos fornecedores.
ItensPedidoCompra	Armazena os produtos associados aos pedidos de compra.
Estoque	Registra as movimentações de entrada, saída e ajustes.
Promocoes	Gerencia campanhas promocionais e descontos associados aos produtos.
Diagrama Entidade-Relacionamento (MER)

O diagrama abaixo representa a estrutura relacional do banco de dados.

Atenção: substitua o caminho abaixo pelo arquivo de imagem do diagrama dentro do repositório.

!Diagrama MER do PapelariaControl

Para mais detalhes, consulte os arquivos de modelagem e os scripts SQL disponíveis na pasta database/ e docs/.

📁 Estrutura do Projeto

A organização do repositório segue a seguinte estrutura:

text
PapelariaControl/
│
├── src/
│   ├── PapelariaControl.sln
│   │
│   └── PapelariaControl/
│       ├── Connection/
│       │   └── ConnectionFactory.cs
│       │
│       ├── Model/
│       │   ├── Cliente.cs
│       │   ├── Produto.cs
│       │   ├── Venda.cs
│       │   └── Usuario.cs
│       │
│       ├── DAO/
│       │   ├── ClienteDAO.cs
│       │   ├── ProdutoDAO.cs
│       │   └── VendaDAO.cs
│       │
│       └── Forms/
│           ├── FrmLogin.cs
│           ├── FrmMenu.cs
│           ├── FrmProdutos.cs
│           └── FrmVendas.cs
│
├── database/
│   ├── script_schema_papelaria.sql
│   └── script_carga_inicial.sql
│
├── docs/
│   ├── modelo_er_papelaria.pdf
│   ├── modelo_er_papelaria.png
│   └── manual_usuario.pdf
│
└── README.md

📋 Pré-requisitos

Antes de instalar e executar o projeto, certifique-se de possuir:

Visual Studio 2022 com a carga de trabalho de desenvolvimento para desktop com .NET.
.NET Framework 4.8 ou SDK compatível com a versão do projeto.
MySQL Server 8.0+.
MySQL Workbench.
Git.
Observação: utilize a versão do .NET compatível com o arquivo de projeto (.csproj). .NET Framework 4.8 e .NET 6/8 são plataformas distintas.
🚀 Instalação
1. Clone o repositório

Abra o terminal e execute:

bash
git clone https://github.com/usuario/PapelariaControl.git


Entre na pasta do projeto:

bash
cd PapelariaControl

Substitua a URL acima pelo endereço real do repositório no GitHub.
2. Abra a solução

Abra o arquivo PapelariaControl.sln, localizado na pasta src/, utilizando o Visual Studio 2022.

3. Restaure as dependências

O Visual Studio poderá restaurar automaticamente os pacotes NuGet necessários, incluindo o MySQL Connector/NET (MySql.Data).

🗃️ Configuração do Banco de Dados
1. Acesse o MySQL Workbench

Conecte-se à sua instância local ou remota do MySQL Server.

2. Execute o script de criação

Abra o arquivo:

text
database/script_schema_papelaria.sql


Execute o script para criar o banco de dados db_papelaria, suas tabelas e respectivas restrições de integridade.

3. Execute a carga inicial

Abra e execute:

text
database/script_carga_inicial.sql


Esse script disponibiliza dados iniciais para testes, como usuários, categorias, produtos e clientes.

4. Configure a conexão

Localize o arquivo:

text
Connection/ConnectionFactory.cs


Configure os parâmetros de conexão com o seu MySQL:

csharp
string connectionString =
    "server=localhost;" +
    "port=3306;" +
    "database=db_papelaria;" +
    "uid=root;" +
    "pwd=sua_senha_aqui;";

Importante: substitua os dados de conexão pelos valores do seu ambiente. Não compartilhe credenciais reais nem envie senhas para o GitHub.
▶️ Execução

Após configurar o banco de dados e restaurar as dependências:

Abra src/PapelariaControl.sln no Visual Studio.
No Gerenciador de Soluções, selecione o projeto PapelariaControl.
Defina-o como projeto de inicialização.
Pressione F5 ou clique em Iniciar.
Aguarde a compilação e inicialização da aplicação.
Realize o login para acessar o sistema.
Credenciais de Teste

Caso o script de carga inicial disponibilize os usuários mencionados, utilize:

Perfil	Usuário	Senha
Administrador	admin	admin123
Operador	operador	user123
Atenção: essas credenciais são destinadas exclusivamente ao ambiente de testes. Altere-as antes de qualquer utilização em produção.
🖼️ Screenshots

Abaixo estão os espaços destinados às capturas de tela das principais funcionalidades do sistema.

Tela de Login

!Tela de Login

Dashboard / Menu Principal

!Dashboard

Gerenciamento de Cadastros

!Cadastro de Produtos e Clientes

Controle de Estoque

!Controle de Estoque

Ponto de Venda (PDV)

!Tela de Vendas

Para exibir as imagens corretamente, adicione os arquivos correspondentes à pasta docs/screenshots/ do repositório.
👨‍💻 Equipe de Desenvolvimento

Projeto desenvolvido pelos seguintes integrantes:

Integrante	Matrícula / RA
Alana Rafaela Nunes Gabriel Ribeiro	922109484
Christhian Kauã Ferreira da Silva	924201643
Elenice Severina Alexandre Santos	923112987
Gabriel de Souza	924103549
Guilherme Cosme Da Silva	924205054
Guilherme Francisquin	924204125
Gustavo Henrique Campos Palermo Hitzschky	924103454
Juan Carlos Leite Furquim de Camargo	924204180
Leonardo Barreto de Sousa Troguilho	923101867
Patricia Kaiane Fernandes Farias	924205009
📄 Documentação

Os materiais complementares do projeto estão disponíveis na pasta docs/:

Modelo Entidade-Relacionamento: documentação da estrutura do banco de dados.
Manual do Usuário: orientações para utilização do sistema.
📌 Considerações Finais

O PapelariaControl busca oferecer uma solução integrada para o gerenciamento de papelarias, reunindo funcionalidades comerciais e administrativas em uma única aplicação.

O projeto também proporciona a aplicação prática de conceitos de programação orientada a objetos, arquitetura em camadas, integração com banco de dados relacionais e desenvolvimento de interfaces gráficas com C#.

Desenvolvido com 💙 pela equipe PapelariaControl.
