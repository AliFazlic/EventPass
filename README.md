# EventPass

EventPass is a full-stack event management and online ticketing platform built with .NET, Angular, and Azure Functions, following Clean Architecture principles and a CQRS approach.

## Overview

The project is organized as a multi-part solution, with the backend structured around Clean Architecture and CQRS:

- `EventPassBE` - ASP.NET Core Web API using Clean Architecture layers (API, Application, Infrastructure, Domain) and CQRS handlers
- `EventPassFE` - Angular frontend
- `EventPassFunctions` - Azure Functions app used for background/notification integration
- `db-backups` - SQL Server backup artifacts

Core capabilities include user and organizer flows, event catalog management, ticketing, cart and orders, reviews, and analytics.

## Tech Stack

- Backend: ASP.NET Core 8, Entity Framework Core (SQL Server), MediatR (CQRS), FluentValidation, JWT auth, SignalR
- Frontend: Angular 20, Angular Material, RxJS, SignalR client
- Serverless: Azure Functions (dotnet-isolated, .NET 8)
- Database: Microsoft SQL Server

## Architecture (CQRS + Clean Architecture)

The backend follows Clean Architecture with clear separation of concerns:

- Domain: core entities and business contracts
- Application: use cases, DTOs, validation, and CQRS Command/Query handlers
- Infrastructure: EF Core persistence, repositories, security, and external service integrations
- API: HTTP endpoints, authentication, middleware, SignalR hubs, and hosting

CQRS is implemented through MediatR by splitting write operations (Commands) from read operations (Queries), which improves maintainability, testability, and feature scaling.

## Repository Structure

```text
EventPassBE/
  EventPass.API/
  EventPass.Application/
  EventPass.Domain/
  EventPass.Infrastructure/
  EventPass.Application.Tests/
EventPassFE/
EventPassFunctions/
db-backups/
```

## Prerequisites

Install these tools before running locally:

- .NET SDK 8.0+
- SQL Server (LocalDB or full SQL Server instance)
- Node.js 20+ and npm
- Angular CLI (optional, because npm scripts are provided)
- Azure Functions Core Tools v4

## Local Setup

### 1) Clone the repository

```bash
git clone <your-repo-url>
cd rs1-2025-26-EventPass
```

### 2) Configure API settings

Update `EventPassBE/EventPass.API/appsettings.json`:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Secret`, `Jwt:Issuer`, `Jwt:Audience`
- `AzureFunctions:SendOrderConfirmationUrl`
- `ReCaptcha:SecretKey` (if reCAPTCHA is enabled in your flow)

### 3) Prepare the database

Use one of the following approaches:

- Option A: Restore the backup from `db-backups/EventPassDB.bak`
- Option B: Create an empty database and apply EF Core migrations

From `EventPassBE`:

```bash
dotnet ef database update --project EventPass.Infrastructure --startup-project EventPass.API
```

The API runs a runtime seed (`DataSeed.SeedAsync`) on startup and inserts sample data when tables are empty.

### 4) Run Azure Functions

From `EventPassFunctions`:

```bash
func start
```

Default endpoint:

```text
http://localhost:7071/api/SendOrderConfirmation
```

If needed, create/update `EventPassFunctions/local.settings.json` with your local values.

### 5) Run Backend API

From `EventPassBE/EventPass.API`:

```bash
dotnet run
```

Default development URLs:

- `https://localhost:7231`
- `http://localhost:5101`

Swagger UI (development):

- `https://localhost:7231/swagger`

SignalR analytics hub:

- `/hubs/analytics`

### 6) Run Frontend

From `EventPassFE`:

```bash
npm install
npm start
```

Frontend URL:

- `http://localhost:4200`

The default frontend API base URL is configured in `src/environments/environment.ts`:

- `https://localhost:7231`

## Running Tests

### Backend tests

```bash
dotnet test EventPassBE/EventPass.Application.Tests/EventPass.Application.Tests.csproj
```

### Frontend tests

```bash
cd EventPassFE
npm test
```

