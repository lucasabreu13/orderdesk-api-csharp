# OrderDesk API

API REST em ASP.NET Core para controle simples de pedidos, clientes e produtos. Montei este projeto para demonstrar uma estrutura em camadas com regras de negocio isoladas, persistencia com EF Core e documentacao via Swagger.

## Stack

- C# / .NET 8
- ASP.NET Core Minimal APIs
- Entity Framework Core
- SQLite para ambiente local
- Docker
- GitHub Actions

## Arquitetura

- `OrderDesk.Domain`: entidades e regras de negocio.
- `OrderDesk.Application`: contratos, DTOs e servicos de caso de uso.
- `OrderDesk.Infrastructure`: EF Core, repositorios e seed de dados.
- `OrderDesk.Api`: endpoints HTTP e configuracao da aplicacao.

## Como rodar

```bash
dotnet restore
dotnet run --project OrderDesk.Api
```

Depois acesse:

```text
http://localhost:5000/swagger
```

Se a porta mudar, o terminal do `dotnet run` mostra a URL correta.

## Endpoints principais

- `GET /api/products`
- `GET /api/products/alerts`
- `GET /api/customers`
- `GET /api/orders`
- `POST /api/orders`

Exemplo de pedido:

```json
{
  "customerId": "copie-um-id-de-/api/customers",
  "items": [
    {
      "productId": "copie-um-id-de-/api/products",
      "quantity": 1
    }
  ]
}
```

## Testes

```bash
dotnet test
```

## Docker

```bash
docker build -t orderdesk-api .
docker run --rm -p 8080:8080 orderdesk-api
```
