# .NET Clean Architecture Template
Opinionated starter template for microservices using .NET (clean architecture, CQRS, MediatR).

![Banner](/mnt/data/A_banner_in_digital_graphic_design_features_Debasn.png)

## Structure
- `src/` - API and services
- `tests/` - unit & integration tests
- `docker-compose.yml` - local environment

## Quickstart
```bash
# restore + run
dotnet restore
dotnet build
dotnet run --project src/Api/Api.csproj
```

## Features
- Layered architecture
- Example CQRS handlers
- Dockerfile + Health checks
