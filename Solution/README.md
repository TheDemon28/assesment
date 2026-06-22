# Products API - RESTful Backend Solution

## Overview

A RESTful API solution built with .NET 8 for performing CRUD operations on Products. The solution follows Clean Architecture principles with a focus on scalability, maintainability, and industry best practices.

## Tech Stack

- **Framework**: .NET 8 with C#
- **API Framework**: ASP.NET Core Web API
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT with refresh token strategy
- **Validation**: FluentValidation
- **Testing**: xUnit, Moq, WebApplicationFactory
- **Documentation**: Swagger/OpenAPI with Swashbuckle
- **Containerization**: Docker and Docker Compose
- **Logging**: Serilog for structured logging

## Project Structure

```
Solution/
├── src/
│   ├── API/                  # ASP.NET Core Web API project
│   ├── Application/          # Application logic layer
│   ├── Domain/               # Domain layer
│   └── Infrastructure/       # Infrastructure layer
├── tests/
│   ├── API.Tests/            # Integration tests
│   └── Application.Tests/    # Unit tests
├── Dockerfile
├── docker-compose.yml
└── ProductsAPI.sln
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (or Docker)
- Docker & Docker Compose (for containerized deployment)

### Local Development

1. Clone the repository
2. Update the connection string in `src/API/appsettings.json`
3. Run the application:

```bash
cd Solution
dotnet restore
dotnet build
dotnet run --project src/API
```

4. Navigate to `https://localhost:5001` for Swagger UI

### Docker Deployment

```bash
cd Solution
docker-compose up --build
```

The API will be available at `http://localhost:5000`

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/auth/register` | Register a new user |
| POST | `/api/v1/auth/login` | Login and get JWT token |
| POST | `/api/v1/auth/refresh-token` | Refresh expired token |
| POST | `/api/v1/auth/revoke-token` | Revoke a refresh token |

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/products` | Get all products (paginated) |
| GET | `/api/v1/products/{id}` | Get product by ID |
| POST | `/api/v1/products` | Create a new product |
| PUT | `/api/v1/products/{id}` | Update a product |
| DELETE | `/api/v1/products/{id}` | Delete a product (Admin only) |

### Items

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/items` | Get all items (paginated) |
| GET | `/api/v1/items/{id}` | Get item by ID |
| GET | `/api/v1/items/product/{productId}` | Get items by product |
| POST | `/api/v1/items` | Create a new item |
| PUT | `/api/v1/items/{id}` | Update an item |
| DELETE | `/api/v1/items/{id}` | Delete an item (Admin only) |

## Authentication Flow

1. Register a new user via `/api/v1/auth/register`
2. Login with credentials to receive JWT + Refresh Token
3. Include JWT in Authorization header: `Bearer {token}`
4. When token expires, use refresh token to get a new JWT
5. Revoke refresh tokens on logout

## Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test tests/Application.Tests
dotnet test tests/API.Tests
```

## Security Features

- JWT authentication with short-lived access tokens (30 min)
- Refresh token rotation strategy
- Role-based authorization (Admin, User)
- Input validation with FluentValidation
- CORS policy configuration
- Global exception handling (no sensitive data exposed)
- Password complexity requirements

## Performance Optimizations

- `AsNoTracking()` for read-only database queries
- Database indexing on frequently queried columns
- Pagination for all collection endpoints
- Response compression middleware
- Async/await pattern throughout
