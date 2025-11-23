# Conventions & Guidelines

This document defines conventions for the `dotnet-clean-architecture-template` so that code stays consistent, readable, and easy to maintain.

---

## 📝 Naming

- **Projects**:
  - `Api`, `Application`, `Domain`, `Infrastructure`, `UnitTests`, `IntegrationTests`.
- **Namespaces**:

  - `Company.Product.Api`
  - `Company.Product.Application`
  - `Company.Product.Domain`
  - `Company.Product.Infrastructure`

- **Classes**:

  - Use `PascalCase`.
  - Suffix interfaces with `I` (e.g. `ICustomerRepository`).
  - Suffix commands/queries with `Command` / `Query`.

- **Files**:
  - One class per file, named after the class (e.g. `CreateCustomerCommand.cs`).

---

## 🧪 Testing Conventions

- Test project naming: `<ProjectName>.UnitTests`, `<ProjectName>.IntegrationTests`.
- Use `Arrange / Act / Assert` structure inside tests.
- Name tests in a descriptive way, for example:
  - `CreateCustomerHandlerTests.Should_Create_Customer_When_Data_Is_Valid`
- Tests should run fast and be deterministic.

---

## 📦 Folder Organization (Application)

Example in `Application`:

```text
Application/
├── Common/
│   ├── Interfaces/
│   └── Behaviors/
├── Customers/
│   ├── Commands/
│   │   └── CreateCustomer/
│   │       ├── CreateCustomerCommand.cs
│   │       ├── CreateCustomerCommandHandler.cs
│   │       └── CreateCustomerCommandValidator.cs
│   └── Queries/
│       └── GetCustomer/
│           ├── GetCustomerQuery.cs
│           ├── GetCustomerQueryHandler.cs
│           └── GetCustomerDto.cs

🔧 Logging & Error Handling

Use structured logging (e.g., Serilog) with properties like:

CorrelationId, UserId, RequestPath.

Do not log sensitive data (passwords, tokens, secrets).

Convert exceptions into standardized responses in the API layer (HTTP status + problem details).

🔐 Security

Validate all inputs at the edge (API) and, where critical, again inside Application.

Use CancellationToken in async methods to support graceful shutdown & timeouts.

Store secrets in environment variables or secret managers (not in source control).

🌐 API Conventions

Use RESTful conventions for endpoints:

GET /customers/{id}

POST /customers

PUT /customers/{id}

DELETE /customers/{id}

Return:

200 OK for successful GET.

201 Created with Location header for successful POST that creates a resource.

400 Bad Request for validation issues.

404 Not Found when resource is missing.

500 Internal Server Error for unhandled exceptions (but log with correlation).

🧬 Dependency Injection

Register Application and Infrastructure services in Api (or a composition root).

Keep constructor injection under control: if you inject too many dependencies, split responsibilities.
```
