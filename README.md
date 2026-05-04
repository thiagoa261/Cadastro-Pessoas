# Cadastro de Pessoas

Aplicação de cadastro de pessoas desenvolvida com ASP.NET MVC, Entity Framework Core, Knockout.js SQL Server.

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (para o SQL Server)

## Banco de dados

Suba o SQL Server via Docker:

```bash
docker-compose up -d
```

## Migrations

### Criar uma nova migration

```bash
dotnet ef migrations add NomeDaMigration
```

> Exemplo: `dotnet ef migrations add AdicionarCampoCPF`

### Aplicar as migrations no banco

```bash
dotnet ef database update
```

### Desfazer a última migration (antes de aplicar)

```bash
dotnet ef migrations remove
```

### Reverter o banco para uma migration específica

```bash
dotnet ef database update NomeDaMigration
```

### Listar todas as migrations

```bash
dotnet ef migrations list
```

## Executar a aplicação

### Execução única

```bash
dotnet run
```

### Execução com recarga automática

```bash
dotnet watch run
```
