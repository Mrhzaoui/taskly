# Taskly API - Clean Architecture with .NET 9

A Task Management API built with .NET 9 following Clean Architecture principles, CQRS pattern, and Domain-Driven Design (DDD).

## Architecture Overview

This project implements Clean Architecture with the following layers:

- **Domain**: Core business logic, entities, and domain events
- **Application**: Use cases, commands, queries, and application services (CQRS)
- **Infrastructure**: Data persistence, external services, and infrastructure concerns
- **API**: Web API controllers and presentation layer

## Features

- ✅ Clean Architecture
- ✅ CQRS (Command Query Responsibility Segregation)
- ✅ Domain-Driven Design (DDD)
- ✅ Domain Events
- ✅ Entity Framework Core with SQL Server
- ✅ MediatR for command/query dispatching
- ✅ FluentValidation for input validation
- ✅ Swagger/OpenAPI documentation
- ✅ Docker support
- ✅ Exception handling middleware
- ✅ Repository pattern

## Technology Stack

- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core 9.0
- SQL Server 2022
- MediatR
- FluentValidation
- AutoMapper
- Swashbuckle (Swagger)
- Docker & Docker Compose

## Getting Started

### Prerequisites

- Docker and Docker Compose installed on your machine
- No need to install .NET 9 locally (runs in Docker)

### Running the Application

1. **Clone the repository** (if not already done):
   ```bash
   git clone <your-repo-url>
   cd Taskly
   ```

2. **Start the application using Docker Compose**:
   ```bash
   # Start the full application
   docker compose up --build
   ```

3. **Wait for the services to start**:
   - SQL Server will start first
   - The API will wait for SQL Server to be healthy
   - Database migrations will run automatically
   - The API will start on http://localhost:8080

4. **Access the API**:
   - **Swagger UI**: http://localhost:8080
   - **API Base URL**: http://localhost:8080/api
   - **Health Check**: http://localhost:8080/health

### API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get task by ID |
| POST | `/api/tasks` | Create new task |
| PUT | `/api/tasks/{id}` | Update existing task |
| GET | `/health` | Health check |

### Sample API Requests

#### Create a Task
```bash
curl -X POST http://localhost:8080/api/tasks \\
  -H "Content-Type: application/json" \\
  -d '{
    "title": "Learn Clean Architecture",
    "description": "Study Clean Architecture principles and implement them in .NET"
  }'
```

#### Get All Tasks
```bash
curl -X GET http://localhost:8080/api/tasks
```

#### Get Task by ID
```bash
curl -X GET http://localhost:8080/api/tasks/{task-id}
```

#### Update a Task
```bash
curl -X PUT http://localhost:8080/api/tasks/{task-id} \\
  -H "Content-Type: application/json" \\
  -d '{
    "title": "Learn Clean Architecture - Updated",
    "description": "Study Clean Architecture principles and implement them in .NET with CQRS"
  }'
```

## Database Migrations

To add new migrations or update the database schema:

```bash
# Access the API container
docker exec -it taskly-api bash

# Add a new migration
dotnet ef migrations add MigrationName --project ../Taskly.Infrastructure --startup-project .

# Update the database
dotnet ef database update --project ../Taskly.Infrastructure --startup-project .
```

### Project Structure

```
src/
├── Taskly.Domain/              # Domain layer
│   ├── Common/                 # Base entities, domain events
│   ├── Entities/               # Domain entities
│   ├── Events/                 # Domain events
│   └── Repositories/           # Repository interfaces
├── Taskly.Application/         # Application layer
│   ├── Common/                 # CQRS interfaces, behaviors
│   ├── DTOs/                   # Data transfer objects
│   └── Tasks/                  # Task-related commands and queries
│       ├── Commands/           # Command handlers
│       └── Queries/            # Query handlers
├── Taskly.Infrastructure/      # Infrastructure layer
│   ├── Persistence/            # EF Core configuration
│   ├── Repositories/           # Repository implementations
│   └── EventHandlers/          # Domain event handlers
└── Taskly.Api/                 # API layer
    ├── Controllers/            # API controllers
    ├── Middleware/             # Custom middleware
    └── Program.cs              # Application startup
```

## Architecture Patterns Implemented

### Clean Architecture
- **Domain**: Contains business logic and rules
- **Application**: Orchestrates domain objects to perform tasks
- **Infrastructure**: Handles data persistence and external services
- **API**: Handles HTTP requests and responses

### CQRS (Command Query Responsibility Segregation)
- **Commands**: Handle write operations (Create, Update, Delete)
- **Queries**: Handle read operations (Get, List)
- **Handlers**: Process commands and queries using MediatR

### Domain-Driven Design (DDD)
- **Entities**: Rich domain models with business logic
- **Domain Events**: Capture important business events
- **Repositories**: Abstract data access
- **Value Objects**: Immutable objects representing concepts

### Repository Pattern
- Abstracts data access logic
- Enables easy testing and mocking
- Implemented in Infrastructure layer

## Validation and Error Handling

- **FluentValidation**: Validates commands and queries
- **Global Exception Handling**: Middleware catches and formats exceptions
- **Problem Details**: RFC 7807 compliant error responses

## Database

- **SQL Server 2022**: Running in Docker container
- **Entity Framework Core**: ORM with code-first migrations
- **Connection String**: Configured for Docker networking

## Testing the Application

1. **Start the application**:
   ```bash
   docker-compose up --build
   ```

2. **Open Swagger UI**: Navigate to http://localhost:8080

3. **Test the endpoints**:
   - Use Swagger UI for interactive testing
   - Or use curl/Postman with the sample requests above

4. **Check logs**:
   ```bash
   docker logs taskly-api
   docker logs taskly-sqlserver
   ```

## Stopping the Application

```bash
# Stop and remove containers
docker-compose down

# Stop and remove containers with volumes (clears database)
docker-compose down -v
```

## Production Considerations

For production deployment, consider:

- Use Azure SQL Database or managed SQL Server
- Configure proper logging (Application Insights, Serilog)
- Add authentication and authorization
- Implement rate limiting
- Add health checks for dependencies
- Configure HTTPS certificates
- Set up monitoring and alerting
- Use secrets management (Azure Key Vault)

## Contributing

1. Follow Clean Architecture principles
2. Write unit tests for new features
3. Use CQRS pattern for new operations
4. Validate input using FluentValidation
5. Implement domain events for important business actions

## License

This project is for educational purposes and demonstrates Clean Architecture with .NET 9.
