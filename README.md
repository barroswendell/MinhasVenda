# MinhasVenda

Sistema simples de controle financeiro para vendas, emprestimos em dinheiro e cartoes emprestados.

## Tecnologias

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Bootstrap
- JavaScript separado por modulo
- DDD, Repository Pattern, Service Layer e Injecao de Dependencia
- Autenticacao por cookie

## Estrutura

```text
MinhasVenda
|-- MinhasVenda.Domain
|   |-- Base
|   |-- Entities
|   |-- Enums
|   |-- Interfaces
|   `-- Security
|-- MinhasVenda.Application
|   |-- DependencyInjection
|   |-- Interfaces
|   |-- Services
|   `-- ViewModels
|-- MinhasVenda.Infrastructure
|   |-- Data
|   |-- DependencyInjection
|   |-- Mappings
|   |-- Migrations
|   `-- Repositories
`-- MinhasVenda.Web
    |-- Controllers
    |-- Views
    `-- wwwroot
        |-- css
        `-- js
```

## Banco de dados

A connection string esta em `MinhasVenda.Web/appsettings.json`:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=MinhasVendaDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"
```

Para atualizar o banco:

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project MinhasVenda.Infrastructure/MinhasVenda.Infrastructure.csproj --startup-project MinhasVenda.Web/MinhasVenda.Web.csproj --context MinhasVendaDbContext
```

## Como executar

```bash
dotnet restore
dotnet build
dotnet run --project MinhasVenda.Web/MinhasVenda.Web.csproj
```

A tela inicial e o Dashboard. O sistema exige login.

## Acesso inicial

O usuario administrador inicial e criado automaticamente quando o sistema inicia e o banco ja esta atualizado.

- Usuario: `admin`
- Senha: `Admin@123`

## Modulos

- Clientes: cadastro, edicao, detalhes e inativacao logica.
- Produtos: cadastro simples de produtos para selecao na venda, sem controle de estoque.
- Vendas: cadastro, filtros, calculo de valor restante, status e registro de pagamentos.
- Emprestimos: calculo de juros, total com juros, valor restante, status e pagamentos.
- Cartoes: cadastro de cartoes, limite, fechamento, vencimento e inativacao.
- Cartoes emprestados: controle de uso do cartao por cliente, valor pago, valor restante e vencimentos.
- Dashboard: resumo geral, graficos e avisos de debitos vencidos por cliente.

## Observacoes de arquitetura

- Controllers apenas coordenam requisicoes e views.
- Regras de negocio ficam nos services da camada Application.
- Persistencia e Entity Framework ficam na camada Infrastructure.
- Entidades, enums e contratos de repositorio ficam na camada Domain.
- JavaScript fica separado em `wwwroot/js`, por modulo.
