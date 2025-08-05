
## Prerequisites

- Docker
- Docker Compose

## Test Commands

All test commands use Docker Compose and work on any platform that supports Docker.

### Basic Test Commands

#### Run All Tests
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests
```

#### Run Tests with Coverage
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --collect:"XPlat Code Coverage" --results-directory /src/TestResults
```

#### Run Tests in Watch Mode (for development)
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet watch test
```

### Filtered Test Commands

#### Run Only Unit Tests
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --filter "FullyQualifiedName!~IntegrationTests"
```

#### Run Only Integration Tests
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

#### Run Specific Test Project
```bash
# Domain tests only
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test tests/Taskly.Domain.UnitTests/

# Application tests only
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test tests/Taskly.Application.UnitTests/

# Integration tests only
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test tests/Taskly.Api.IntegrationTests/
```

### Advanced Test Commands

#### Run Tests with Detailed Output
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --verbosity detailed
```

#### Run Tests and Generate Coverage Report
```bash
docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --collect:"XPlat Code Coverage" --results-directory /src/TestResults --logger trx --logger "console;verbosity=detailed"
```

#### Build Test Container Only
```bash
docker compose -f docker-compose.test.yml build taskly-tests
```

## Test Structure

The project includes three types of tests:

### Domain Tests (`Taskly.Domain.UnitTests`)
- Tests business logic and domain entities
- Tests domain events
- No external dependencies

### Application Tests (`Taskly.Application.UnitTests`)
- Tests command and query handlers
- Tests validation logic
- Uses mocked dependencies

### Integration Tests (`Taskly.Api.IntegrationTests`)
- Tests complete API workflows
- Tests HTTP endpoints
- Uses in-memory database

## Makefile Shortcuts

For convenience, you can also use these Makefile commands:

```bash
make test                 # Run all tests
make test-coverage       # Run tests with coverage
make test-watch         # Run tests in watch mode
```

## Coverage Reports

Coverage reports are generated in the `Taskly-Api/TestResults/` directory when using the coverage commands. Look for files with `.coverage` extensions and associated HTML reports.

## Troubleshooting

### Tests Fail to Start
1. Ensure Docker is running
2. Build the test container: `docker compose -f docker-compose.test.yml build taskly-tests`
3. Check for syntax errors in test files

### Coverage Reports Not Generated
1. Ensure you're using the coverage command with `--collect:"XPlat Code Coverage"`
2. Check the `/src/TestResults/` directory inside the container
3. Coverage files are generated with GUID names - look for folders with coverage data

### Container Build Issues
1. Clean Docker cache: `docker system prune -f`
2. Rebuild without cache: `docker compose -f docker-compose.test.yml build --no-cache taskly-tests`

## Example Workflow

1. **Start Development Testing (Watch Mode)**
   ```bash
   docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet watch test
   ```

2. **Run Full Test Suite Before Commit**
   ```bash
   docker compose -f docker-compose.test.yml run --rm taskly-tests
   ```

3. **Generate Coverage Report**
   ```bash
   docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --collect:"XPlat Code Coverage" --results-directory /src/TestResults
   ```

This setup ensures that all team members can run tests consistently regardless of their operating system or local .NET installation.
