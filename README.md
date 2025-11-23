[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Documentation](https://img.shields.io/badge/documentation-view-blue.svg)](/docs)
[![GitHub issues](https://img.shields.io/github/issues/Debasnan10/dotnet-clean-architecture-template)](https://github.com/Debasnan10/dotnet-clean-architecture-template/issues)

# .NET Clean Architecture Template

A production-ready starter template for building modular and testable .NET applications using Clean Architecture.

This template gives you a solid foundation for building enterprise-grade services, so you can focus on business logic instead of boilerplate.

---

## Core Principles

This template is built on a few key ideas:

- **Clean Architecture:** Business logic is the core, independent of frameworks and infrastructure.
- **Separation of Concerns:** A clear and logical project structure: `Api`, `Application`, `Domain`, and `Infrastructure`.
- **Dependency Inversion:** Dependencies flow inward. Outer layers depend on inner layers, not the other way around.
- **Testability:** The most critical logic (Application and Domain) is easy to unit test without external dependencies.

---

## Project Structure

The solution is organized into four main projects, following Clean Architecture principles:

```
src/
├── Api/              # ASP.NET Core API - The entry point for your application.
├── Application/      # Contains all application logic, including use cases (CQRS), DTOs, and validation.
├── Domain/           # Your core business models, entities, and domain-specific logic.
└── Infrastructure/   # Implements external concerns like databases, file systems, or external APIs.
```

**Dependency Flow:**

`Api` → `Application` → `Domain`

The `Infrastructure` layer implements interfaces defined in the `Application` layer, keeping it decoupled from the core logic.

---

## Tech Stack

- **.NET 9** (or latest LTS)
- **ASP.NET Core** for the API layer
- **MediatR** for implementing the CQRS pattern
- **FluentValidation** for request validation
- **AutoMapper** for object-to-object mapping
- **NUnit** for testing

---

## Getting Started

1.  **Clone the repository:**

    ```bash
    git clone https://github.com/Debasnan10/dotnet-clean-architecture-template.git
    cd dotnet-clean-architecture-template
    ```

2.  **Restore and build the solution:**

    ```bash
    dotnet restore
    dotnet build
    ```

3.  **Run the API:**
    ```bash
    dotnet run --project src/Api/CleanArchitecture.Api.csproj
    ```
    The API will be available at `http://localhost:5000`, and you can access the Swagger UI at `http://localhost:5000/swagger`.

---

## How to Add a New Feature

This template is designed to make adding new features straightforward. For a detailed walkthrough, see the [architecture documentation](docs/architecture.md).

Here’s a quick example for a "Create Customer" feature:

1.  **Domain:** Define the `Customer` entity.
2.  **Application:**
    - Create a `CreateCustomerCommand`.
    - Implement a `CreateCustomerCommandHandler` to process the command.
    - Define an `ICustomerRepository` interface for persistence.
3.  **Infrastructure:** Implement the `ICustomerRepository` using your preferred data store (e.g., Entity Framework Core).
4.  **API:** Create an endpoint in a controller that sends the `CreateCustomerCommand` to MediatR.

---

## Testing

The solution includes two test projects:

- `tests/UnitTests`: For testing the `Domain` and `Application` layers.
- `tests/IntegrationTests`: For testing the `Api` and `Infrastructure` layers.

You can run all tests with the following command:

```bash
dotnet test
```

---

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
