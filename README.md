# HR Management System

A Human Resources Management System built with **.NET 10**, following **Clean Architecture** principles and a CQRS-based approach using **MediatR**.

The solution consists of an ASP.NET Core Web API for business logic and a Blazor Web App for the user interface.

> 🚧 **Project Status:** Under active development.

## Features

### Human Resources Management

- Employee management
- Department and position management
- Employee position assignments
- Leave type management
- Leave requests with approval, rejection, and cancellation workflows
- Degree and education management

### Identity and Access Management

- User self-registration (new users are assigned the `User` role)
- Password-based authentication using JWT
- Refresh token support
- Password change
- User, role, and user-role management
- Soft deletion for security-related entities
- Rate limiting

## Architecture

The solution follows Clean Architecture principles, separating domain logic, application use cases, infrastructure concerns, and presentation.

| Project | Responsibility |
|---|---|
| `Core.Domain` | Domain entities, enums, and domain exceptions |
| `Core.Application` | CQRS commands and queries, handlers, DTOs, validation, and mapping |
| `Infrastructure.Persistence` | Entity Framework Core data access for HR data |
| `Infrastructure.Identity` | ASP.NET Core Identity, authentication, user and role management |
| `Infrastructure.Services` | External integrations such as email |
| `WebAPI` | REST API |
| `HR_BlazorApp` | Blazor Web App (Interactive Server) |

The Blazor application communicates with the Web API only over HTTP, using typed `HttpClient` classes. Business logic stays in the API and Application layers.

## Tech Stack

- **Framework:** .NET 10 / ASP.NET Core
- **Frontend:** Blazor Web App (Interactive Server)
- **Database:** SQL Server
- **ORM:** Entity Framework Core
- **Authentication:** ASP.NET Core Identity and JWT
- **Mediator:** MediatR
- **Validation:** FluentValidation
- **Object Mapping:** AutoMapper

## Business Rules

### Employee Positions

- An employee cannot hold two positions with overlapping assignment dates.
- A position with any assignment history cannot be deleted.
- A position cannot be moved to another department through an update.

### Leave Management

- New leave requests are created with the `Pending` status.
- Only `Pending` leave requests can be edited.
- The leave end date is inclusive.
- Only `Pending` and `Approved` requests are considered when checking for date overlaps.
- An employee can cancel an approved leave request before its start date.
- Only `Pending` and `Cancelled` leave requests can be deleted.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### 1. Clone the Repository

```bash
git clone https://github.com/naghmehjalal/HR_CleanArchitect.git
cd HR_CleanArchitect
```

### 2. Configure the Database

Set your SQL Server connection string in `WebAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "AppConnectionString": "Server=<your-server>;Database=DB_HRCleanArch;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Configure Application Secrets

Never commit sensitive values to source control.

```bash
cd WebAPI
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<a-long-random-key>"
dotnet user-secrets set "Seed:Admin:Email" "<admin-email>"
dotnet user-secrets set "Seed:Admin:Password" "<strong-password>"
cd ..
```

### 4. Apply Database Migrations

```bash
dotnet ef database update --context PersistenceContext --project Infrastructure.Persistence --startup-project WebAPI
dotnet ef database update --context SecurityContext --project Infrastructure.Identity --startup-project WebAPI
```

### 5. Configure the Blazor API Address

Set the API base address in the Blazor app's configuration. By default, the API runs at `https://localhost:7208`.

### 6. Run the Applications

Trust the local HTTPS development certificate (first time only):

```bash
dotnet dev-certs https --trust
```

Then run the API and the Blazor app in separate terminals:

```bash
dotnet run --project WebAPI --launch-profile https
```

```bash
dotnet run --project HR_BlazorApp
```

## Roadmap

- [x] Core HR modules in the API
- [x] Identity API
- [x] Blazor login page
- [ ] Remaining Blazor pages
- [ ] End-to-end authentication flow testing
- [ ] Email confirmation resend
- [ ] Google authentication
- [ ] SMS authentication (Kavenegar)
- [ ] Fine-grained authorization using role claims and policies
