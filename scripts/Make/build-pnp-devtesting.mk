# Makefile for managing the Plug and Play (PnP) Development & Testing Environment

# Variables
COMPOSE_FILE := ../docker/docker-compose.developing.yml
PROJECT_NAME := storia-pnp-dev

.PHONY: help build up down restart logs ps

help:
	@echo "Usage: make [target]"
	@echo "Targets:"
	@echo "  build    Build or rebuild the services"
	@echo "  up       Create and start the containers in detached mode"
	@echo "  down     Stop and remove the containers, networks, and volumes"
	@echo "  restart  Restart all services"
	@echo "  logs     Follow the logs of all services"
	@echo "  ps       List all running containers for this project"

build:
	@echo "Building services..."
	@docker-compose -f $(COMPOSE_FILE) -p $(PROJECT_NAME) build

up:
	@echo "Starting up services in detached mode..."
	@docker-compose -f $(COMPOSE_FILE) -p $(PROJECT_NAME) up --build -d

down:
	@echo "Stopping and removing services..."
	@docker-compose -f $(COMPOSE_FILE) -p $(PROJECT_NAME) down -v --remove-orphans

restart: down up

logs:
	@echo "Following logs..."
	@docker-compose -f $(COMPOSE_FILE) -p $(PROJECT_NAME) logs -f

ps:
	@echo "Listing running containers..."
	@docker-compose -f $(COMPOSE_FILE) -p $(PROJECT_NAME) ps
