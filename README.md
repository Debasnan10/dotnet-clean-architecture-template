# .NET Clean Architecture Template

A production-grade, opinionated starter template for building **modular, testable, cloud-ready microservices** using **.NET** and **Clean Architecture** principles.

> **Goal:** Give teams a solid, enterprise-friendly foundation so they can focus on business logic instead of repeatedly reinventing architecture, patterns, and boilerplate.

---

## 🧱 Core Principles

This template is built around a few strong ideas:

- **Clean Architecture** – business rules at the center, independent of frameworks and infrastructure.
- **Separation of Concerns** – clear layering: **API → Application → Domain → Infrastructure**.
- **Dependency Inversion** – outer layers depend on inner layers, not the other way around.
- **Testability** – most business logic lives in **Application** and **Domain**, which are easy to unit test.
- **Cloud-Ready** – the layout is container-friendly and Kubernetes-ready.
- **Evolution-Friendly** – easy to add new features, integrations, or delivery mechanisms without breaking core domain logic.

---

## 🏗️ High-Level Architecture

The template follows a classic Clean Architecture layering:

```text
+---------------------------+
|         API Layer         |  -> ASP.NET Core (Controllers / Minimal APIs)
+---------------------------+
            |
            v
+---------------------------+
|     Application Layer     |  -> Use Cases, DTOs, Services, CQRS, Validators
+---------------------------+
            |
            v
+---------------------------+
|       Domain Layer        |  -> Entities, Value Objects, Domain Events
+---------------------------+
            |
            v
+---------------------------+
|    Infrastructure Layer   |  -> EF Core / Dapper, Repos, External Services
+---------------------------+

Mermaid View
flowchart TD
  API[API Layer<br/>ASP.NET Core] --> APP[Application Layer<br/>Use Cases, CQRS]
  APP --> DOM[Domain Layer<br/>Entities, Value Objects, Events]
  APP --> INFRA[Infrastructure Layer<br/>DB, External APIs, Messaging]


API: Handles HTTP, authentication, DTOs and request/response mapping.

Application: Orchestrates use cases; has no clue about database or transport details.

Domain: Pure business rules. No external dependencies.

Infrastructure: DB access, integrations, messaging, file systems, etc.

📂 Project Structure

A typical layout:

dotnet-clean-architecture-template/
├── src/
│   ├── Api/                  # ASP.NET Core API (presentation)
│   ├── Application/          # Use cases, DTOs, CQRS, interfaces
│   ├── Domain/               # Entities, Value Objects, Domain Events
│   └── Infrastructure/       # EF Core, Repositories, external services
│
├── tests/
│   ├── UnitTests/            # Pure unit tests (Domain + Application)
│   └── IntegrationTests/     # API + Infrastructure tests
│
├── docs/
│   ├── architecture.md       # Deep dive into the architecture
│   └── conventions.md        # Coding & project conventions
│
├── docker-compose.yml        # Local dev stack (optional)
├── Dockerfile                # Service containerization
└── README.md


You can adjust the structure to your own taste, but the direction of dependencies should stay the same:

Api → depends on Application

Application → depends on Domain and abstractions in Infrastructure

Domain → depends on nothing

Infrastructure → depends on Application (for interfaces) and Domain (for models)

🛠️ Tech Stack

Language & Runtime

.NET 8 (or latest LTS)

C#

API

ASP.NET Core (Controllers / Minimal APIs)

FluentValidation / custom validation (optional)

Data Access

EF Core or Dapper (replace sample implementation as needed)

Repository & Unit of Work patterns (where appropriate)

Patterns

Clean Architecture

CQRS (queries vs commands)

MediatR (optional) for in-process messaging

Domain Events for side effects

DevOps & Observability (recommended)

Docker / Docker Compose

Health checks (/health endpoints)

OpenTelemetry (traces/metrics/logs)

Serilog / structured logging

🚀 Getting Started
1. Clone the repo
git clone https://github.com/<your-username>/dotnet-clean-architecture-template.git
cd dotnet-clean-architecture-template

2. Restore & build
dotnet restore
dotnet build

3. Run the API

Assuming the API project is at src/Api:

dotnet run --project src/Api/Api.csproj


By default, the API will start on https://localhost:5001 or https://localhost:7042 depending on your profile.

🧪 Testing

The template is designed so that most of the business logic is testable without hitting the network or database.

Example test setup:

dotnet test


Recommended testing strategy:

Unit tests -> tests/UnitTests

Domain entities

Application services / handlers

Integration tests -> tests/IntegrationTests

API endpoints (using WebApplicationFactory or similar)

Repository calls against a test database (e.g., Testcontainers + Postgres)

🧩 How to Add a New Feature

Example: “Create Customer” feature.

Domain (Domain project)

Add Customer entity and any value objects (e.g. Email).

Application (Application project)

Add CreateCustomerCommand + CreateCustomerHandler.

Add DTOs / request models if needed.

Add interface in Application for persistence, e.g. ICustomerRepository.

Infrastructure (Infrastructure project)

Implement ICustomerRepository with EF Core / Dapper.

Add migrations if using EF Core.

API (Api project)

Add endpoint POST /customers that maps HTTP request → CreateCustomerCommand.

Return proper HTTP status codes and problem details on errors.

Tests

Add unit tests for Customer entity and CreateCustomerHandler.

Add integration test for POST /customers.

Check docs/architecture.md for a more detailed walkthrough.

🔍 Clean Architecture in Practice

In this template, dependencies flow inward:

API knows about Application contracts, not implementation details.

Application only depends on Domain and abstractions for infrastructure.

Domain depends on nothing else.

This allows you to:

Swap out data access (e.g., in-memory → Postgres → another DB).

Change how external services are called (e.g., HTTP → gRPC → message bus) without breaking business logic.

Run rich tests at the Application/Domain level without infrastructure.

For a deeper explanation, see docs/architecture.md.

📦 Docker & Containerization

Basic example (simplified):

docker build -t dotnet-clean-arch-template .
docker run -p 8080:8080 dotnet-clean-arch-template


You can plug this into Kubernetes later using the same image.

✅ Roadmap Ideas

Add OpenAPI/Swagger configuration + sample auth.

Integrate Serilog + OpenTelemetry.

Integrate a real database (Postgres) with EF Core or Dapper.

Add background worker service (e.g., src/Worker) for jobs and messaging.

Add sample CI/CD pipeline (GitHub Actions) for build + test + docker push.

🧾 License

You can add your chosen license here (MIT, Apache-2.0, etc.) depending on how you plan to share this template.
```
