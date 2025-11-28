#!/bin/bash

# Exit immediately if a command exits with a non-zero status.
set -e

# Define the docker-compose file path
COMPOSE_FILE="$(dirname "$0")/docker-compose.yml"

# Start MinIO
echo "Starting MinIO..."
sudo docker compose -f "$COMPOSE_FILE" up -d

# Wait for MinIO to be ready
echo "Waiting for MinIO to be ready..."
WAIT_TIMEOUT=60
SECONDS=0
while true; do
  if [ $SECONDS -ge $WAIT_TIMEOUT ]; then
    echo "Timeout: MinIO is not ready after $WAIT_TIMEOUT seconds."
    sudo docker compose -f "$COMPOSE_FILE" logs minio
    sudo docker compose -f "$COMPOSE_FILE" down
    exit 1
  fi

  # Use curl to check the health endpoint
  if curl -s "http://localhost:9000/minio/health/live" > /dev/null; then
    echo "MinIO is ready."
    break
  fi

  sleep 2
  SECONDS=$((SECONDS+2))
done

# Determine the .NET executable path
if [ -f "$(dirname "$0")/../../.dotnet_path.unix" ]; then
    DOTNET_PATH=$(cat "$(dirname "$0")/../../.dotnet_path.unix")
else
    echo "Error: .dotnet_path.unix not found. Please run 'make sdk-install' at the root."
    exit 1
fi

# Run the tests
echo "Running tests..."
"$DOTNET_PATH/dotnet" test "$(dirname "$0")/Storia.DataLake.Sink.Tests.csproj"

# Capture the exit code of the test command
TEST_EXIT_CODE=$?

# Stop and remove the container
echo "Stopping MinIO..."
sudo docker compose -f "$COMPOSE_FILE" down

# Exit with the test command's exit code
exit $TEST_EXIT_CODE
