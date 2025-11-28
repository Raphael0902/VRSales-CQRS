#!/bin/bash
#
# This script generates client SDKs in multiple languages from the OpenAPI specification.
# It requires the openapi-generator-cli to be installed via npx or globally.
#

set -e

# The path to the local OpenAPI specification file
OPENAPI_SPEC_FILE="docs/Swagger.json"
BASE_OUTPUT_DIR="sdks"

# --- TypeScript SDK ---
TS_OUTPUT_DIR="$BASE_OUTPUT_DIR/typescript"
echo "--- Generating TypeScript client SDK... ---"
npx @openapitools/openapi-generator-cli generate \
    -i "$OPENAPI_SPEC_FILE" \
    -g "typescript-axios" \
    -o "$TS_OUTPUT_DIR" \
    --additional-properties=npmName=@storia/typescript-sdk,npmVersion=1.0.0,supportsES6=true,useSingleRequestParameter=true \
    --git-user-id "storia-bot" \
    --git-repo-id "storia-typescript-sdk"
echo "TypeScript SDK generated successfully in $TS_OUTPUT_DIR"
echo ""


# --- Python SDK ---
PY_OUTPUT_DIR="$BASE_OUTPUT_DIR/python"
echo "--- Generating Python client SDK... ---"
npx @openapitools/openapi-generator-cli generate \
    -i "$OPENAPI_SPEC_FILE" \
    -g "python" \
    -o "$PY_OUTPUT_DIR" \
    --additional-properties=packageName=storia_sdk,projectName=storia-sdk,packageVersion=1.0.0 \
    --git-user-id "storia-bot" \
    --git-repo-id "storia-python-sdk"
echo "Python SDK generated successfully in $PY_OUTPUT_DIR"
echo ""


# --- Go SDK ---
GO_OUTPUT_DIR="$BASE_OUTPUT_DIR/go"
echo "--- Generating Go client SDK... ---"
npx @openapitools/openapi-generator-cli generate \
    -i "$OPENAPI_SPEC_FILE" \
    -g "go" \
    -o "$GO_OUTPUT_DIR" \
    --additional-properties=packageName=storiasdk,packageVersion=1.0.0 \
    --git-user-id "storia-bot" \
    --git-repo-id "storia-go-sdk"
echo "Go SDK generated successfully in $GO_OUTPUT_DIR"
echo ""

echo "All SDKs generated successfully."
