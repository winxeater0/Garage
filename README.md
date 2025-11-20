# GarageSolution
Backend solution for garage allocation system.

Projects:
- Garage.Api (Web API)
- Garage.Application (services / DTOs / interfaces)
- Garage.Domain (entities)
- Garage.Infrastructure (EF Core, Identity, persistence, seed)
- Garage.Tests.Integration (integration tests)

## How to run

- Ensure .NET 8 SDK installed
- From /backend run: `dotnet build GarageSolution.sln`
- To run with Docker: `docker-compose up --build`
- API will be available at http://localhost:5000
