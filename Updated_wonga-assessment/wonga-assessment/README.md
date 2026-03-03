# Wonga Developer Assessment

A production-ready microservices application built with **Blazor WASM**, **C# ASP.NET Core 8**, **PostgreSQL**, and **Docker**.

---

## Architecture Overview

```
┌─────────────────────────────────────────────────┐
│      Blazor WASM Frontend  (Nginx :80)          │
│   /register  /login  /profile (JWT protected)   │
└──────────────────┬──────────────────────────────┘
                   │ HTTP
┌──────────────────▼──────────────────────────────┐
│         API Gateway - YARP  :8081               │
│   /api/auth/** → Auth Service                   │
│   /api/users/** → Users Service (JWT required)  │
└────────┬─────────────────────┬───────────────────┘
         │                     │
┌────────▼──────────┐ ┌────────▼───────────────────┐
│  Auth Service     │ │  Users Service              │
│  :5001            │ │  :5002                      │
│  Clean Arch       │ │  Clean Architecture         │
│  MediatR + CQRS   │ │  MediatR + CQRS             │
│  BCrypt + JWT     │ │  JWT Authorization          │
└────────┬──────────┘ └────────┬────────────────────┘
         │                     │
┌────────▼──────────┐ ┌────────▼────────────────────┐
│  DB: wonga_auth   │ │  DB: wonga_users             │
│  (credentials)    │ │  (profiles)                  │
└───────────────────┘ └─────────────────────────────┘
          Both on PostgreSQL 16 :5432
```

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Blazor WebAssembly (.NET 8) |
| API Gateway | YARP Reverse Proxy |
| Backend | ASP.NET Core 8 Web API |
| Architecture | Clean Architecture + CQRS + MediatR |
| Auth | JWT Bearer Tokens + BCrypt password hashing |
| Database | PostgreSQL 16 (separate DBs per service) |
| ORM | Entity Framework Core 8 (code-first) |
| Validation | FluentValidation |
| Testing | xUnit + Moq + FluentAssertions |
| Containerization | Docker + Docker Compose |

---

## Project Structure

```
wonga-assessment/
├── src/
│   ├── Services/
│   │   ├── Auth/
│   │   │   ├── Wonga.Auth.Domain/         # Entities, base types
│   │   │   ├── Wonga.Auth.Application/    # CQRS commands/queries, interfaces
│   │   │   ├── Wonga.Auth.Infrastructure/ # EF Core, JWT, BCrypt, HttpClient
│   │   │   └── Wonga.Auth.API/            # ASP.NET Core Web API + Swagger
│   │   └── Users/
│   │       ├── Wonga.Users.Domain/
│   │       ├── Wonga.Users.Application/
│   │       ├── Wonga.Users.Infrastructure/
│   │       └── Wonga.Users.API/
│   ├── ApiGateway/
│   │   └── Wonga.Gateway/                 # YARP gateway with JWT validation
│   └── Frontend/
│       └── Wonga.Web/                     # Blazor WASM (Register/Login/Profile)
├── tests/
│   ├── Wonga.Auth.UnitTests/
│   ├── Wonga.Auth.IntegrationTests/
│   └── Wonga.Users.UnitTests/
├── scripts/
│   └── init-databases.sh                  # Creates PostgreSQL databases
├── docker-compose.yml
├── build.ps1
└── Wonga.sln
```

---

## Prerequisites

- [Docker Desktop](https://docs.docker.com/get-docker/) (with Docker Compose v2)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) *(for local dev / tests only)*

---

## Running with Docker (Recommended)

### Quick Start

```powershell
# From the project root:
docker compose up --build -d
```

This builds all images and starts 5 containers:

| Container | URL |
|---|---|
| Blazor Frontend | http://localhost:80 |
| API Gateway | http://localhost:8081 |
| Auth Service Swagger | http://localhost:5001/swagger |
| Users Service Swagger | http://localhost:5002/swagger |
| PostgreSQL | localhost:5432 |

### Using the build script

```powershell
# Run tests then start all containers
./build.ps1

# Start without running tests
./build.ps1 -NoBuild

# Run tests only
./build.ps1 -Action test

# Stop everything
./build.ps1 -Action down

# View logs
./build.ps1 -Action logs
```

---

## Running Locally (Without Docker)

### 1. Start PostgreSQL

```bash
docker run -d --name pg \
  -e POSTGRES_USER=wonga \
  -e POSTGRES_PASSWORD=wonga_secret \
  -p 5432:5432 postgres:16-alpine
```

Create databases:

```bash
docker exec -it pg psql -U wonga -c "CREATE DATABASE wonga_auth;"
docker exec -it pg psql -U wonga -c "CREATE DATABASE wonga_users;"
```

### 2. Run Auth Service

```powershell
cd src/Services/Auth/Wonga.Auth.API
dotnet run
# Available at: http://localhost:5001
```

### 3. Run Users Service

```powershell
cd src/Services/Users/Wonga.Users.API
dotnet run
# Available at: http://localhost:5002
```

### 4. Run Gateway

```powershell
cd src/ApiGateway/Wonga.Gateway
dotnet run
# Available at: http://localhost:8081
```

### 5. Run Frontend

```powershell
cd src/Frontend/Wonga.Web
dotnet run
# Available at: http://localhost:5000
```

---

## API Endpoints

### Auth Service (`/api/auth`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | None | Register a new user |
| `POST` | `/api/auth/login` | None | Login and receive JWT |

**Register Request:**
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "password": "Password1"
}
```

**Login Request:**
```json
{
  "email": "john@example.com",
  "password": "Password1"
}
```

**Login Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAt": "2026-03-04T00:00:00Z"
}
```

### Users Service (`/api/users`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/users/{id}` | JWT Required | Get user profile |

**User Details Response:**
```json
{
  "id": "3fa85f64-...",
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "createdAt": "2026-03-03T12:00:00Z"
}
```

---

## Running Tests

```powershell
# All tests
dotnet test Wonga.sln

# Unit tests only
dotnet test tests/Wonga.Auth.UnitTests
dotnet test tests/Wonga.Users.UnitTests

# Integration tests
dotnet test tests/Wonga.Auth.IntegrationTests
```

---

## Design Decisions

### Clean Architecture
Each microservice follows strict layer separation:
- **Domain** — pure C# entities, no framework dependencies
- **Application** — CQRS commands/queries via MediatR, FluentValidation pipeline behaviour
- **Infrastructure** — EF Core, JWT generation, BCrypt, HTTP clients
- **API** — thin controllers, delegates to MediatR

### CQRS with MediatR
All business logic is expressed as Commands (writes) and Queries (reads) handled by dedicated handlers, making the codebase easy to test and extend.

### Separate Databases
Each microservice owns its database schema (`wonga_auth`, `wonga_users`). They never directly query each other's data — communication is via HTTP.

### JWT Strategy
- Auth Service **issues** JWT tokens containing `userId` and `email`
- API Gateway validates JWT for protected routes before proxying
- Users Service also validates JWT and enforces that users can only access their own profile

### EF Core Code-First Migrations
Migrations run automatically on startup via `db.Database.Migrate()`, ensuring the schema is always up to date when a container starts.

---

## Environment Variables

| Variable | Description | Default |
|---|---|---|
| `ConnectionStrings__AuthDb` | Auth DB connection string | See `appsettings.json` |
| `ConnectionStrings__UsersDb` | Users DB connection string | See `appsettings.json` |
| `JwtSettings__SecretKey` | JWT signing key (min 32 chars) | Set in compose |
| `JwtSettings__Issuer` | JWT issuer | `wonga-auth-api` |
| `JwtSettings__Audience` | JWT audience | `wonga-client` |
| `ServiceUrls__UsersService` | Auth→Users internal URL | `http://wonga-users-api:5002` |

> **Production Note:** Replace the `JwtSettings__SecretKey` with a secure random value (min 32 chars) and manage secrets via Docker secrets or a vault solution.
