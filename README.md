# Taskly - Full-Stack Task Management Application

A modern task management application built with .NET 9 API and React frontend, fully containerized with Docker.

##  Architecture

```
Taskly/
├── Taskly-Api/          # .NET 9 Web API
│   ├── src/
│   │   ├── Taskly.Api/           # API layer
│   │   ├── Taskly.Application/   # Application layer
│   │   ├── Taskly.Domain/        # Domain layer
│   │   └── Taskly.Infrastructure/# Infrastructure layer
│   └── ...
├── Taskly-Frontend/     # React + TypeScript + Vite
│   ├── src/
│   └── ...
├── docker/              # Docker configurations
│   ├── Dockerfile.api
│   ├── Dockerfile.api.dev
│   ├── Dockerfile.frontend
│   ├── Dockerfile.frontend.dev
│   ├── Dockerfile.migrate
│   └── nginx.conf
├── scripts/             # Management scripts
└── docker-compose*.yml  # Container orchestration
```

##  Quick Start

### Prerequisites
- Docker
- Docker Compose

### Setup

1. **Clone and start**
   ```bash
   git clone <repository-url>
   cd Taskly
   make start
   ```

2. **Access the application**
   - Frontend: http://localhost:3000
   - API: http://localhost:8080
   - Database: localhost:1433 (sa/YourStrong@Passw0rd)

### Testing

The project includes comprehensive unit and integration tests that run in Docker containers, working across all platforms (Windows, macOS, Linux).

```bash
# Quick test commands
make test                 # Run all tests
make test-unit           # Run only unit tests  
make test-integration    # Run only integration tests
make test-coverage       # Run tests with coverage report
make test-watch          # Run tests in watch mode

# Or use Docker Compose directly (cross-platform)
docker compose -f docker-compose.test.yml run --rm taskly-tests
```

 **For detailed testing instructions, see [TESTING.md](TESTING.md)**

**Test Structure:**
- **Domain Tests** - Entity business logic and domain events
- **Application Tests** - Command/Query handlers and validation  
- **Integration Tests** - Full API workflow testing

## Available Scripts

| Command | Description |
|---------|-------------|
| `make start` | Start application |
| `make stop` | Stop all services |
| `make test` | Run all tests in Docker |
| `make test-unit` | Run only unit tests |
| `make test-integration` | Run only integration tests |
| `make test-coverage` | Run tests with coverage report |
| `make test-watch` | Run tests in watch mode |
| `make migrate` | Run database migrations |
| `make clean` | Clean up containers and volumes |

**For detailed testing commands, see [TESTING.md](TESTING.md)**

## Manual Commands

```bash
# Start application
docker compose up --build -d

# View logs
docker compose logs -f

# Stop application
docker compose down
```

### Database Operations
```bash
# Run migrations manually
docker build -f docker/Dockerfile.migrate -t taskly-migrate ./Taskly-Api
docker run --rm --network taskly_taskly-network taskly-migrate

# Access database
docker exec -it taskly-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -C
```

##  Configuration

### Environment Variables

Create `.env` file (automatically created by setup script):

```env
# Database Configuration
MSSQL_SA_PASSWORD=YourStrong@Passw0rd
MSSQL_PID=Express

# API Configuration
ASPNETCORE_ENVIRONMENT=Development
API_PORT=8080

# Frontend Configuration
FRONTEND_PORT=3000
VITE_API_URL=http://localhost:8080
```

##  Services

### SQL Server
- Image: `mcr.microsoft.com/mssql/server:2022-latest`
- Port: 1433
- Credentials: sa/YourStrong@Passw0rd

### API (.NET 9)
- Optimized ASP.NET Core runtime
- Port: 8080

### Frontend (React + Vite)
- Static files served by nginx
- Port: 3000

##  Troubleshooting

### Common Issues

1. **Port conflicts**
   ```bash
   # Check if ports are in use
   sudo netstat -tlnp | grep :3000
   sudo netstat -tlnp | grep :8080
   ```

2. **Database connection issues**
   ```bash
   # Check SQL Server health
   docker exec taskly-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -C -Q "SELECT 1"
   ```

3. **Permission issues**
   ```bash
   # Fix script permissions
   chmod +x scripts/*.sh
   ```

### Logs
```bash
# View all logs
docker compose logs -f

# View specific service logs
docker compose logs -f taskly-api
docker compose logs -f taskly-frontend
```

##  Tags & Versions

- .NET: 9.0
- Node.js: 20 LTS
- SQL Server: 2022 Express
- React: 19.x
- TypeScript: 5.x

##  License

This project is licensed under the MIT License.
