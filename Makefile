.PHONY: help start stop clean migrate logs build test test-watch test-coverage test-unit test-integration

# Default target
help: ## Show this help message
	@echo "Taskly - Full-Stack Application"
	@echo "Available commands:"
	@awk 'BEGIN {FS = ":.*##"; printf "\n"} /^[a-zA-Z_-]+:.*?##/ { printf "  \033[36m%-15s\033[0m %s\n", $$1, $$2 }' $(MAKEFILE_LIST)

start: ## Start application
	@docker compose up --build -d

stop: ## Stop all services
	@docker compose down

clean: ## Clean up containers and volumes
	@docker compose down -v
	@docker system prune -f

migrate: ## Run database migrations
	@docker build -f docker/Dockerfile.migrate -t taskly-migrate ./Taskly-Api
	@docker run --rm --network taskly_taskly-network taskly-migrate

test: ## Run all tests in Docker
	@echo "🧪 Running all tests..."
	@docker compose -f docker-compose.test.yml build taskly-tests
	@docker compose -f docker-compose.test.yml run --rm taskly-tests

test-watch: ## Run tests in watch mode for development
	@echo "🧪 Running tests in watch mode..."
	@docker compose -f docker-compose.test.yml build taskly-tests
	@docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet watch test

test-coverage: ## Run tests with coverage report
	@echo "🧪 Running tests with coverage..."
	@docker compose -f docker-compose.test.yml build taskly-tests
	@docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --collect:"XPlat Code Coverage" --results-directory /src/TestResults

test-unit: ## Run only unit tests (Domain + Application)
	@echo "🧪 Running unit tests..."
	@docker compose -f docker-compose.test.yml build taskly-tests
	@docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --filter "FullyQualifiedName!~IntegrationTests"

test-integration: ## Run only integration tests
	@echo "🧪 Running integration tests..."
	@docker compose -f docker-compose.test.yml build taskly-tests
	@docker compose -f docker-compose.test.yml run --rm taskly-tests dotnet test --filter "FullyQualifiedName~IntegrationTests"

logs: ## Show logs
	@docker compose logs -f

build: ## Build all images
	@docker compose build

status: ## Show status of all containers
	@docker compose ps 2>/dev/null || echo "No containers running"

shell-api: ## Open shell in API container
	@docker exec -it taskly-api /bin/bash

shell-frontend: ## Open shell in frontend container
	@docker exec -it taskly-frontend /bin/sh

shell-db: ## Open SQL Server shell
	@docker exec -it taskly-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -C
