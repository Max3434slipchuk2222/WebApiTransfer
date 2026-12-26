# WebApiTransfer — Passenger Transfer Booking API

REST API backend for a passenger transfer booking platform, paired with the React web client [Transfer_React](https://github.com/Max3434slipchuk2222/Transfer_React).

## Tech Stack

- **Runtime & Framework:** C#, ASP.NET Core 9 (`net9.0`)
- **Database & ORM:** PostgreSQL, Entity Framework Core 9 (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- **Auth & Security:** ASP.NET Core Identity, JWT Bearer Authentication, Google OAuth
- **Mapping & Docs:** AutoMapper, Swagger / OpenAPI (`Swashbuckle.AspNetCore`)
- **Email & Containers:** SMTP Email Service, Docker

## Architecture

The solution follows a layered structure separating domain entities, business logic, and the HTTP API:

- **`Domain/`** — Core entities (`BaseEntity`, `Identity`, `Location`, `TransportationEntity`, `TransportationStatusEntity`, `CartEntity`).
- **`Core/`** — Business logic services (`AuthService`, `UserService`, `CountryService`, `CityService`, `TransportationService`, `CartService`, `ImageService`, `JwtTokenService`, `EmailService`, `SmtpService`, `DbSeeder`), interfaces, DTOs/models, AutoMapper profiles, SMTP helpers, and validators (`City`, `Country`).
- **`WebApiTransfer/`** — REST controllers (`AccountController`, `CountriesController`, `CitiesController`, `TransportationController`, `CartController`, `GoogleService`), filters, Swagger configuration, and `Dockerfile`.

## Key Features

- User registration and login with JWT tokens and Google OAuth
- Password recovery flow via SMTP email
- CRUD operations for countries, cities, and transportations
- Shopping cart management
- Image upload handling
- Initial database seeding (`DbSeeder`)
- Interactive API documentation with Swagger UI

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL](https://www.postgresql.org/)
- [Docker](https://www.docker.com/) *(optional)*

### Configuration

> **Security note:** Never commit real passwords, API keys, or JWT secrets into `appsettings.json`. Store local and production values in `dotnet user-secrets` or environment variables.

Required configuration keys:

- `ConnectionStrings:DefaultConnection` — PostgreSQL connection string
- `Jwt:Key` — Symmetric signing key for JWT tokens
- `Google:ClientId` — Google OAuth client ID
- `EmailSettings:SmtpServer`, `EmailSettings:Port`, `EmailSettings:SenderEmail`, `EmailSettings:SenderPassword` — SMTP settings for password recovery emails
- `ClientUrl` — Frontend base URL
- `DirImageName` — Local directory name for uploaded images

### Run Locally

```bash
cd WebApiTransfer

# Configure secrets locally (example)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=transfer;Username=postgres;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:Key" "YOUR_STRONG_SECRET_KEY"

# Apply EF Core migrations
dotnet ef database update

# Start the API
dotnet run
```

### Run with Docker

```bash
docker build -t webapi-transfer .
docker run -d -p 8080:8080 --env-file .env --name webapi-transfer webapi-transfer
```
