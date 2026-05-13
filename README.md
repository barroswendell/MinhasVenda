# MinhasVenda

Sistema simples de controle financeiro para vendas, emprestimos em dinheiro e cartoes emprestados.

## Tecnologias

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core
- PostgreSQL
- Supabase
- Render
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

O projeto foi preparado para PostgreSQL. Em desenvolvimento, a connection string padrao esta em `MinhasVenda.Web/appsettings.json`:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=MinhasVendaDb;Username=postgres;Password=postgres;Include Error Detail=true"
```

Em producao, configure a variavel de ambiente:

```text
ConnectionStrings__DefaultConnection
```

Exemplo para Supabase usando Session Pooler:

```text
Host=aws-0-SA-REGIAO.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.SEUREF;Password=SUA_SENHA_DO_BANCO;SSL Mode=Require;Trust Server Certificate=true
```

O sistema aplica as migrations automaticamente ao iniciar e cria o usuario administrador inicial se ele ainda nao existir.

## Como executar localmente

```bash
dotnet restore
dotnet build
dotnet run --project MinhasVenda.Web/MinhasVenda.Web.csproj
```

A tela inicial e o Dashboard. O sistema exige login.

## Acesso inicial

- Usuario: `admin`
- Senha: `Admin@123`

## Deploy no Render com Supabase

1. Crie um projeto no Supabase.
2. No painel do Supabase, clique em `Connect` e copie a connection string do `Session Pooler`.
3. Converta para o formato do Npgsql, usando `Host`, `Port`, `Database`, `Username`, `Password`, `SSL Mode` e `Trust Server Certificate`.
4. Suba este repositorio para GitHub.
5. No Render, crie um `Web Service` usando Docker ou importe o `render.yaml`.
6. Configure a variavel `ConnectionStrings__DefaultConnection` com a connection string do Supabase.
7. Configure `ASPNETCORE_ENVIRONMENT` como `Production`.
8. Faça o deploy.

Arquivos de deploy incluidos:

- `Dockerfile`
- `.dockerignore`
- `render.yaml`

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
