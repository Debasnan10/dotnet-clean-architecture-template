# Architecture Overview

This document describes the **Clean Architecture** approach used in the `dotnet-clean-architecture-template` and how each layer fits together in a real-world application.

---

## 🎯 Goals

- Keep **business logic at the center** and independent from frameworks.
- Make the system **easy to test**, especially the critical business rules.
- Allow **infrastructure concerns to evolve** (DB, message bus, storage) without rewriting the core domain.
- Support **modern delivery**: containers, Kubernetes, CI/CD and continuous evolution.

---

## 🏗️ Layers in Detail

### 1. API Layer (`src/Api`)

**Responsibility:** Handle everything related to HTTP/transport:

- Routing & endpoints (Controllers or Minimal APIs).
- Authentication / authorization.
- Model binding & validation.
- Mapping between external contracts (DTOs) and internal Application models.
- Handling HTTP response codes & error formats.

**Key Design Points:**

- The API should be **thin**: no business decisions here.
- Use DTOs or request models that are specific to HTTP contracts.
- Translate exceptions & validation issues into standardized responses (e.g. ProblemDetails).

---

### 2. Application Layer (`src/Application`)

**Responsibility:** Orchestrate **use cases**.

- Commands & Queries (if using CQRS).
- Use case handlers / services.
- Input/Output models (DTOs) that represent use case contracts.
- Interfaces for external services (e.g. `ICustomerRepository`, `INotificationService`).
- Cross-cutting concerns (via decorators or pipeline behaviors) such as:
  - Validation
  - Caching
  - Transaction management
  - Authorization checks

The Application layer **does not know**:

- What database is used.
- How HTTP is implemented.
- Where the service is deployed.

It only knows interfaces and domain rules.

---

### 3. Domain Layer (`src/Domain`)

**Responsibility:** Represent **core business rules** and language.

- Entities (`Customer`, `Order`, `Product`).
- Value Objects (`Email`, `Money`, `Address`).
- Domain Events (`OrderPlaced`, `PaymentReceived`).
- Domain services (business operations that involve multiple entities).

**Characteristics:**

- No external dependencies (no EF annotations, no HTTP clients).
- Rich behavior: methods on entities, domain invariants, encapsulation.
- The domain model should speak the **ubiquitous language** of the business.

---

### 4. Infrastructure Layer (`src/Infrastructure`)

**Responsibility:** Provide concrete implementations for things the Application layer needs:

- Database mappings (EF Core DbContext, Dapper queries).
- Repository implementations.
- Outgoing HTTP/gRPC clients for external services.
- Message bus integration (e.g., Kafka, RabbitMQ, Azure Service Bus).
- File storage, caching, key vaults, etc.

**Rules:**

- Infrastructure **depends on** Application/Domain (for interfaces & models).
- Application **does not depend** on Infrastructure directly.
- Configure dependency injection bindings here (e.g. `services.AddScoped<ICustomerRepository, CustomerRepository>()`).

---

## 🔁 Dependency Flow

```mermaid
graph TD
  A[Api] --> B[Application]
  B --> C[Domain]
  B --> D[Infrastructure (via abstractions)]
  D --> C


Or in text:

Api → Application → Domain
           ↑
           └── Infrastructure

🔄 Request Lifecycle (Example)

Example: Create Order

Client sends POST /orders with JSON payload.

API layer:

Validates request model.

Maps JSON → CreateOrderCommand.

Calls Application via mediator/service (_mediator.Send(command)).

Application layer:

Handler validates business rules.

Loads required entities via repositories.

Updates domain model (Order aggregate).

Raises domain events if needed.

Persists via repository (implemented in Infrastructure).

Infrastructure:

Uses EF Core/Dapper to persist to database.

Optionally publishes messages to a bus.

Application returns a result DTO to API.

API maps result → HTTP response (201 Created, etc.).

✅ Advantages of This Architecture

Isolation of business logic: easy to reason about and test.

Easier refactoring: changing data storage or transport doesn’t break the core.

Better test coverage: Domain & Application layers can be tested without infra.

Gradual evolution: add features and infrastructure over time without big rewrites.

⚠️ What Not to Do

Don’t let Infrastructure dependencies leak into Application or Domain:

No DbContext in Application handlers.

No HTTP client logic in API controllers beyond calling Application services.

Don’t put business logic inside controllers.

Don’t share database schemas directly with clients (use separate DTOs).

🔍 Examples to Add (Recommended)

In this template, you can add sample implementations like:

Customer entity with invariants (e.g., valid email required).

CreateCustomerCommand + CreateCustomerHandler.

CustomerRepository (Infrastructure) backing onto EF Core.

A sample POST /customers endpoint.

Each of these will showcase how the architecture holds together from HTTP → Domain → DB.

For code examples, see also docs/conventions.md and the tests/ projects.
```
