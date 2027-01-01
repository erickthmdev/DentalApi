# DentalApi

RESTful API for dental clinic management, built with C#, ASP.NET Core and PostgreSQL.

The project provides patient management, appointment scheduling, dental records and financial tracking, with JWT authentication and automated tests.

## Technologies

- C# and ASP.NET Core 9
- Entity Framework Core
- PostgreSQL
- JWT Bearer Authentication
- AutoMapper
- xUnit and Moq
- Docker
- Scalar API Reference

## Features

### Patients
- Patient registration and management
- Patient search
- Appointment and spending summaries
- Input validation

### Appointments
- Appointment scheduling
- Status management
- Rescheduling
- Scheduling conflict detection

### Dental Records
- Digital odontogram
- Tooth surface records
- Treatment history

### Financial Management
- Receivables and payables
- Payment status tracking
- Financial summaries
- Transaction validation

### Authentication
- JWT-based authentication
- Password hashing with BCrypt
- Protected endpoints
- Role-based access for user registration

## Architecture

The application follows a layered architecture.

```text
backend/
├── DentalApi.sln
├── src/
│   ├── DentalApi.API/
│   │   ├── Controllers/
│   │   └── Properties/launchSettings.json
│   ├── DentalApi.Application/
│   │   ├── DTOs/
│   │   ├── Mappings/
│   │   ├── Repositories/ (contratos)
│   │   ├── Services/
│   │   │   ├── Interfaces/
│   │   │   └── Implementations/
│   │   └── DependencyInjection/
│   ├── DentalApi.Domain/
│   │   └── Entities/
│   └── DentalApi.Infrastructure/
│       ├── Data/
│       ├── Migrations/
│       └── Repositories/Implementations/
├── tests/
│   ├── DentalApi.UnitTests/
│   └── DentalApi.IntegrationTests/
├── Dockerfile
├── .dockerignore
└── README.md
```

### Responsibilities

| Layer | Responsibility |
|---|---|
| Controllers | HTTP requests and responses |
| Services | Business logic |
| Repositories | Data access |
| DTOs | Request and response contracts |
| Models | Domain entities |
| Mappings | Object transformations |

## Getting Started

### Prerequisites

- .NET 9 SDK
- PostgreSQL
- Git

Docker is optional for containerized execution.

### 1. Clone the repository

```bash
git clone https://github.com/erickthmdev/DentalApi.git
cd DentalApi
```

### 2. Configure environment variables

Create a `.env` file inside `backend/` (the working directory of the API).

```env
CONNECTION_STRING=Host=localhost;Port=5432;Database=YOUR_DATABASE;Username=YOUR_USERNAME;Password=YOUR_PASSWORD
JWT_KEY=YOUR_SECURE_SIGNING_KEY
JWT_ISSUER=DentalApi
JWT_AUDIENCE=DentalApiClient
```

Replace the example values with your local configuration.

Use a strong, randomly generated JWT signing key of at least 32 bytes.

Never commit `.env` files, passwords or signing keys.

### 3. Run the API

From the `backend` directory

```bash
dotnet restore
dotnet run --project ./src/DentalApi.API/DentalApi.API.csproj
```

The application applies pending Entity Framework Core migrations on startup (skipped in the `Testing` environment).

### 4. Explore the API

In the Development environment, open `/scalar` using the address shown in the terminal.

The health endpoint is available at `/health`.

## Automated Tests

The test suite uses xUnit and Moq.

Run the tests from the `backend` directory

```bash
dotnet test
```

Coverage includes

- Patient validation
- Appointment status validation
- Scheduling conflict handling
- Financial validation
- Authentication service behavior
- JWT validation
- Unauthorized HTTP access

## Docker

### Build the image

From the `backend` directory

```bash
docker build -t dentalapi:local .
```

### Run the container

Create a local `.env.docker.local` file inside `backend` with the same environment variables described above.

For PostgreSQL running on the Windows host, use `host.docker.internal` as the database host.

```bash
docker run --rm --name dentalapi-local -p 127.0.0.1:8080:8080 --env-file ./.env.docker.local -e ASPNETCORE_ENVIRONMENT=Development dentalapi:local
```

Check the health endpoint

http://localhost:8080/health

The container runs as a non-root user.

### Stop the container

```bash
docker stop dentalapi-local
```

## Engineering Practices

- Dependency injection
- Repository pattern
- DTO-based contracts
- Input validation
- Soft deletion
- Database migrations
- Automated testing
- Multi-stage Docker builds

## Security Notes

Environment files and secrets are excluded from version control and Docker build contexts.

The Docker example is intended for local development. Production deployment requires HTTPS, secure secret management and a reviewed database migration strategy.

.NET 9 is out of support. A future upgrade to a supported .NET release is recommended before production deployment.

## Author

**Erick** — Backend Developer

GitHub [@erickthmdev](https://github.com/erickthmdev)
