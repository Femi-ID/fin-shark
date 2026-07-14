# FinShark

A stock tracking REST API built with ASP.NET Core, backed by SQL Server and secured with JWT authentication. Users can browse stocks, comment on them, and build personal portfolios. Stock data is pulled on-demand from the [Financial Modeling Prep](https://site.financialmodelingprep.com/) API when a requested symbol isn't already in the database.

## Tech Stack

- **Framework:** .NET 10 / ASP.NET Core Web API
- **Database:** SQL Server (Express) via Entity Framework Core
- **Auth:** ASP.NET Core Identity + JWT Bearer tokens
- **API Docs:** OpenAPI (built-in) + Scalar UI
- **External data:** Financial Modeling Prep API

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or LocalDB / Developer Edition)
- EF Core CLI: `dotnet tool install --global dotnet-ef`
- A free [Financial Modeling Prep API key](https://site.financialmodelingprep.com/developer/docs)

## Setup

### 1. Clone and restore

```bash
git clone https://github.com/<your-username>/finshark.git
cd finshark/api
dotnet restore
```

### 2. Configure secrets

This project uses .NET User Secrets for local dev — nothing sensitive lives in `appsettings.json`.

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=finshark;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "JWT:SigningKey" "<a-long-random-string-at-least-32-chars>"
dotnet user-secrets set "FMPKey" "<your-fmp-api-key>"
```

Adjust the connection string if you're using LocalDB (`(localdb)\MSSQLLocalDB`) or a different SQL Server instance.

### 3. Apply migrations

Creates the database and tables, and seeds default Identity roles.

```bash
dotnet ef database update
```

### 4. Run

```bash
dotnet watch run
```

The API will be available at `http://localhost:5156`. The Scalar API reference UI is at `http://localhost:5156/scalar/v1`.

## API Endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/account/register` | Public | Create a new user account |
| POST | `/api/account/login` | Public | Authenticate and receive a JWT |
| GET | `/api/stock` | Bearer | List stocks with optional filters |
| GET | `/api/stock/{id}` | Bearer | Get a single stock by id |
| POST | `/api/stock` | Bearer | Create a new stock |
| PUT | `/api/stock/{id}` | Bearer | Update a stock |
| DELETE | `/api/stock/{id}` | Bearer | Delete a stock |
| GET | `/api/comment` | Bearer | List all comments |
| GET | `/api/comment/{id}` | Bearer | Get a single comment |
| POST | `/api/comment/{symbol}` | Bearer | Post a comment on a stock (fetches from FMP if new) |
| PUT | `/api/comment/{id}` | Bearer | Update a comment |
| DELETE | `/api/comment/{id}` | Bearer | Delete a comment |
| GET | `/api/portfolio` | Bearer | Get the current user's portfolio |
| POST | `/api/portfolio?symbol={symbol}` | Bearer | Add a stock to the portfolio |
| DELETE | `/api/portfolio?symbol={symbol}` | Bearer | Remove a stock from the portfolio |

### Query parameters on `GET /api/stock`

- `CompanyName` — exact match on company name
- `Industry` — exact match on industry
- `MinMarketCap` / `MaxMarketCap` — inclusive range on market cap
- Combine any of them; unset fields are ignored

## Testing with Scalar

1. Start the app and open `/scalar/v1`
2. Register a user via `POST /api/account/register`
3. Log in via `POST /api/account/login` and copy the `token` field from the response
4. Click the **Authentication** button in Scalar's sidebar → paste the token (no `Bearer ` prefix) → Save
5. Protected endpoints now include the `Authorization: Bearer <token>` header automatically

## Project Structure

```
api/
├── Controllers/       # HTTP endpoints
├── Data/              # ApplicationDBContext, EF configuration
├── Dtos/              # Request/response DTOs, grouped by entity
├── Helpers/           # Query objects, shared utilities
├── Interfaces/        # Repository and service contracts
├── Mappers/           # Entity <-> DTO mapping extensions
├── Migrations/        # EF Core migrations
├── Models/            # Domain entities (Stock, Comment, AppUser)
├── Repository/        # Data access implementations
├── Service/           # External integrations (FMP)
└── Program.cs         # Composition root
```

## License

MIT
