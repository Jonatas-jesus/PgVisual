# Pg_Visual | Sistema de Gerenciamento de Papelaria

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square) ![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square) ![Windows Forms](https://img.shields.io/badge/Windows-WinForms-0078D4?style=flat-square) ![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?style=flat-square) ![MVC](https://img.shields.io/badge/Arquitetura-MVC%20%2B%20DAO-555555?style=flat-square)

## Sobre o projeto

O Pg_Visual é uma aplicação desktop desenvolvida como atividade acadêmica de Programação Visual do curso de Ciência da Computação. O sistema centraliza a gestão de uma papelaria, integrando cadastros, estoque, vendas, compras e relatórios em uma interface gráfica conectada ao MySQL.

O objetivo é aplicar conceitos de programação orientada a objetos, persistência relacional, organização em camadas e integridade das operações comerciais, reduzindo controles manuais e facilitando o acompanhamento do negócio.

## Funcionalidades

| Módulo | Recursos |
| --- | --- |
| Autenticação | Login, verificação de senha e perfis administrador e operador |
| Dashboard | Indicadores gerenciais e acesso aos módulos |
| Clientes | Cadastro, pesquisa, edição, desativação e reativação |
| Categorias | Cadastro e organização dos produtos |
| Fornecedores | Cadastro e associação com produtos |
| Produtos | Cadastro, pesquisa, filtro por categoria, preços e estoque |
| Usuários | Gerenciamento de contas e perfis |
| Estoque | Entradas, saídas, histórico e consulta de estoque baixo |
| Vendas | Registro de itens, cálculo de total e baixa automática de estoque |
| Pedidos de compra | Registro de pedidos e entrada de estoque no recebimento |
| Promoções | Cadastro e associação com produtos |
| Relatórios | Consulta por período e exportação CSV |

## Tecnologias utilizadas

- C# e .NET 8 (`net8.0-windows`)
- Windows Forms, com interfaces construídas programaticamente
- MySQL 8.0.16 ou superior e MySQL Workbench
- MySql.Data 26.10.0
- Visual Studio 2022
- Git e GitHub

## Arquitetura

O projeto utiliza uma organização inspirada em MVC, complementada pelo padrão DAO e por uma camada de serviços. A separação de responsabilidades facilita manutenção, reutilização de código e evolução do sistema.

```mermaid
flowchart TD
    V[View - Windows Forms] --> C[Controller]
    C --> S[Services]
    C --> D[DAO]
    S --> D
    C --> M[Model]
    D --> M
    D --> B[Database - ConexaoMySQL]
    B --> DB[(MySQL)]
```

| Camada | Responsabilidade |
| --- | --- |
| Model | Entidades e metadados dos cadastros |
| View | Interface gráfica e interação com o usuário |
| Controller | Validação e encaminhamento das operações |
| DAO | Consultas e persistência de dados |
| Services | Regras de negócio e operações transacionais |
| Database | Configuração da conexão MySQL |
| Utils | Funções auxiliares, incluindo hash de senhas |

### Estrutura do repositório

```text
atv_final/
├── atv_final/
│   ├── Controller/
│   ├── DAO/
│   ├── Database/
│   ├── Docs/
│   │   ├── diagrama-banco.jpeg
│   │   └── Modelagem_Pg_Visual.pdf
│   ├── Model/
│   ├── Resources/
│   ├── Services/
│   ├── SQL/
│   │   └── papelaria_db.sql
│   ├── Utils/
│   ├── View/
│   ├── Program.cs
│   └── atv_final.csproj
├── atv_final.slnx
├── .gitignore
├── README.md
└── TESTES.md
```

## Banco de dados

O banco `papelaria_db` possui 14 tabelas e duas views. A estrutura utiliza chaves primárias, estrangeiras e restrições para representar os relacionamentos e preservar a integridade dos registros.

| Tabela | Finalidade |
| --- | --- |
| Usuarios | Contas e perfis de acesso |
| Clientes | Dados dos clientes |
| Categorias | Classificação dos produtos |
| Fornecedores | Dados dos fornecedores |
| Produtos | Catálogo e preços |
| FornecedorProduto | Associação fornecedor-produto |
| Estoque | Saldo e estoque mínimo |
| Vendas | Cabeçalho das vendas |
| ItensVenda | Produtos e quantidades vendidos |
| PedidosCompra | Pedidos aos fornecedores |
| ItensPedidoCompra | Produtos dos pedidos |
| Promocoes | Condições e vigência das promoções |
| PromocaoProduto | Associação promoção-produto |
| MovimentacoesEstoque | Histórico das movimentações |

### Relacionamentos muitos-para-muitos (N:N)

- Fornecedores e produtos: `FornecedorProduto`.
- Vendas e produtos: `ItensVenda`.
- Pedidos de compra e produtos: `ItensPedidoCompra`.
- Promoções e produtos: `PromocaoProduto`.

As views `vw_estoque_baixo` e `vw_vendas_diarias` auxiliam as consultas gerenciais.

### Diagrama do banco de dados — MySQL Workbench

![Diagrama do banco de dados papelaria_db](atv_final/Docs/diagrama-banco.jpeg)

*Representação visual das tabelas e relacionamentos do sistema.*

- [Documentação da modelagem (PDF)](atv_final/Docs/Modelagem_Pg_Visual.pdf)
- [Script SQL completo](atv_final/SQL/papelaria_db.sql)

## Segurança e integridade

- Hash de senhas com PBKDF2-SHA256 e salt.
- Conexão configurada por variável de ambiente, sem necessidade de inserir credenciais no código-fonte.
- Consultas SQL parametrizadas.
- Perfis de acesso administrador e operador.
- Exclusão lógica e reativação nos cadastros.
- Transações com commit e rollback nas operações de negócio.
- Controle de saldo e registro das movimentações de estoque.

## Instalação e execução

### Pré-requisitos

Windows, Visual Studio 2022 atualizado com a carga de trabalho **Desenvolvimento para desktop com .NET**, SDK .NET 8, MySQL Server 8.0.16+ e, opcionalmente, MySQL Workbench.

### 1. Clonar o repositório

```bash
git clone https://github.com/Jonatas-jesus/atv_final.git
cd atv_final
```

### 2. Configurar o banco de dados

Abra o arquivo [papelaria_db.sql](atv_final/SQL/papelaria_db.sql) no MySQL Workbench e execute-o em uma instalação nova. Se o banco já estiver configurado, não execute novamente o script sem conferir os dados existentes.

### 3. Configurar a conexão

No PowerShell, execute o comando abaixo, substituindo usuário, senha e porta pelos valores do seu ambiente:

```powershell
[Environment]::SetEnvironmentVariable('ATV_FINAL_CONNECTION_STRING', 'Server=localhost;Port=3306;Database=papelaria_db;Uid=SEU_USUARIO;Pwd=SUA_SENHA;', 'User')
```

Reinicie o Visual Studio após configurar a variável. Não publique credenciais reais.

### 4. Executar a aplicação

1. Abra `atv_final.slnx` no Visual Studio atualizado. Caso o formato não seja reconhecido, abra `atv_final/atv_final.csproj`.
2. Restaure os pacotes NuGet.
3. Compile com `Ctrl + Shift + B`.
4. Execute com `F5`.

### Acesso de demonstração

| Campo | Valor |
| --- | --- |
| Login | `admin` |
| Senha | `PgVisual@2026` |

Credenciais destinadas exclusivamente à massa fictícia de testes. Altere a senha antes de qualquer uso real.

## Interface do sistema

<!-- Adicione capturas reais em atv_final/Docs/screenshots/ e retire os comentários das imagens correspondentes. -->

### Tela de login
<!-- ![Login](atv_final/Docs/screenshots/login.png) -->

### Dashboard
<!-- ![Dashboard](atv_final/Docs/screenshots/dashboard.png) -->

### Cadastro de produtos
<!-- ![Produtos](atv_final/Docs/screenshots/produtos.png) -->

### Controle de estoque
<!-- ![Estoque](atv_final/Docs/screenshots/estoque.png) -->

### Vendas
<!-- ![Vendas](atv_final/Docs/screenshots/vendas.png) -->

## Testes e limitações

O [roteiro de validação](TESTES.md) descreve testes de autenticação, cadastros, estoque, vendas, compras, promoções, permissões e relatórios. A existência do roteiro não equivale à comprovação de execução dos testes.

Na versão atual, as promoções podem ser cadastradas e associadas a produtos, mas não são aplicadas automaticamente às vendas. A exportação de relatórios é realizada em CSV. A aplicação deve ser compilada e validada no Windows antes da utilização definitiva.

## Possíveis evoluções

- Aplicação automática de promoções nas vendas.
- Exportação de relatórios em PDF e Excel.
- Ampliação dos testes automatizados.
- Aprimoramento dos indicadores e gráficos gerenciais.

## Contexto acadêmico e integrantes

**Curso:** Ciência da Computação  
**Disciplina:** Programação Visual  
**Projeto:** Pg_Visual — Sistema de Gerenciamento de Papelaria

<!-- Preencha os nomes e RAs reais dos integrantes antes da entrega. -->

## Repositório

[github.com/Jonatas-jesus/atv_final](https://github.com/Jonatas-jesus/atv_final)
