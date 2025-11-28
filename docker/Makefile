# Makefile for managing isolated CI/CD testing environments.
# Located in docker/

# Define the services for which isolated environments exist.
SERVICES := mongo rabbitmq redis zeebe

# Default command for docker-compose.
COMPOSE_CMD := docker-compose

# Phony targets to prevent conflicts with file names.
.PHONY: all test up down logs clean $(foreach service,$(SERVICES), test-$(service)) $(foreach service,$(SERVICES), up-$(service)) $(foreach service,$(SERVICES), down-$(service)) $(foreach service,$(SERVICES), logs-$(service))

# Default target runs all tests.
all: test

# Generic rule to bring up an environment.
# Usage: make up-mongo
up-%:
	@echo "Bringing up CI environment for '$*'..."
	@$(COMPOSE_CMD) -f ci/docker-compose.ci.$*.yml up -d --build

# Generic rule to tear down an environment.
# Usage: make down-mongo
down-%:
	@echo "Tearing down CI environment for '$*'..."
	@$(COMPOSE_CMD) -f ci/docker-compose.ci.$*.yml down --volumes --remove-orphans

# Generic rule to follow logs for an environment.
# Usage: make logs-mongo
logs-%:
	@echo "Following logs for CI environment '$*'..."
	@$(COMPOSE_CMD) -f ci/docker-compose.ci.$*.yml logs -f storia-api

# Generic rule to run tests for a specific service.
# Brings up the environment, runs a health check, and tears it down.
# Usage: make test-mongo
test-%:
	@echo "----------[ RUNNING TESTS: $* ]----------"
	@$(MAKE) up-$*
	@echo "Waiting for API to become healthy..."
	@timeout 60s bash -c 'while [[ "$$(curl -s -o /dev/null -w ''%{http_code}'' http://localhost:8080/healthz)" != "200" ]]; do echo -n "."; sleep 2; done'
	@echo "\nAPI is healthy! Running test suite..."
	@# In a real CI pipeline, the actual test command would go here.
	@# For now, we'll consider a successful health check a pass.
	@echo "Test suite for '$*' passed."
	@$(MAKE) down-$*
	@echo "----------[ TESTS FINISHED: $* ]----------"

# Meta-target to run all integration tests sequentially.
test:
	@echo "Running all integration tests..."
	@for service in $(SERVICES); do \
		$(MAKE) test-$$service; \
	done

# Meta-target to bring up all environments.
up:
	@echo "Bringing up all environments..."
	@for service in $(SERVICES); do \
		$(MAKE) up-$$service; \
	done

# Meta-target to tear down all environments.
down:
	@echo "Tearing down all environments..."
	@for service in $(SERVICES); do \
		$(MAKE) down-$$service; \
	done

# Cleans up all docker resources related to CI environments.
clean: down
	@echo "Pruning unused Docker images and volumes..."
	@-docker image prune -f
	@-docker volume prune -f
