# Makefile for Docker operations
# Usage: make [target]

.PHONY: help start stop restart logs clean build rebuild status health

help: ## Show this help message
	@echo "Datum Microservices Docker Commands"
	@echo ""
	@echo "Usage: make [target]"
	@echo ""
	@echo "Targets:"
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | awk 'BEGIN {FS = ":.*?## "}; {printf "  %-15s %s\n", $$1, $$2}'

start: ## Start all services
	docker-compose up -d
	@echo "Services started. Check status with: make status"

stop: ## Stop all services
	docker-compose down

restart: ## Restart all services
	docker-compose restart

logs: ## View logs for all services
	docker-compose logs -f

logs-auth: ## View logs for AuthService
	docker-compose logs -f authservice

logs-property: ## View logs for PropertyService
	docker-compose logs -f propertyservice

logs-content: ## View logs for ContentService
	docker-compose logs -f contentservice

logs-document: ## View logs for DocumentService
	docker-compose logs -f documentservice

logs-apikey: ## View logs for ApiKeyService
	docker-compose logs -f apikeyservice

build: ## Build all service images
	docker-compose build

rebuild: ## Rebuild all service images (no cache)
	docker-compose build --no-cache

status: ## Show service status
	docker-compose ps

health: ## Check health of all services
	@echo "Checking service health..."
	@curl -s http://localhost:5058/health || echo "AuthService: Not responding"
	@curl -s http://localhost:5281/health || echo "PropertyService: Not responding"
	@curl -s http://localhost:5001/health || echo "ContentService: Not responding"
	@curl -s http://localhost:5002/health || echo "DocumentService: Not responding"
	@curl -s http://localhost:5003/health || echo "ApiKeyService: Not responding"

clean: ## Stop and remove all containers, networks, and volumes
	docker-compose down -v
	docker image prune -f
	docker volume prune -f

shell-auth: ## Open shell in AuthService container
	docker exec -it datum-authservice /bin/bash

shell-sql: ## Open SQL Server command line
	docker exec -it datum-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd

up: start ## Alias for start
down: stop ## Alias for stop

