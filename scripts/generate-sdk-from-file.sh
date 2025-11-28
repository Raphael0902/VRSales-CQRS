#!/bin/bash

# This script generates client SDKs from a local OpenAPI specification file.
# It requires the openapi-generator-cli to be installed.

set -e

# --- Configuration ---
# The path to the OpenAPI specification file.
OPENAPI_SPEC_FILE="${1:-./openapi.json}"
# The version for the generated SDK package.
SDK_VERSION="${2:-1.0.0}"

# Output directories for the generated SDKs.
OUTPUT_DIR_TS="./sdk/typescript"
OUTPUT_DIR_CSHARP="./sdk/csharp"

# --- Validation ---
if [ ! -f "$OPENAPI_SPEC_FILE" ]; then
    echo "Error: OpenAPI specification file not found at '$OPENAPI_SPEC_FILE'"
    exit 1
fi

echo "--- Generating SDKs Version: $SDK_VERSION ---"

# --- TypeScript SDK Generation ---
echo "Generating TypeScript client SDK..."
rm -rf $OUTPUT_DIR_TS
npx @openapitools/openapi-generator-cli generate \
    -i "$OPENAPI_SPEC_FILE" \
    -g "typescript-axios" \
    -o "$OUTPUT_DIR_TS" \
    --additional-properties=npmName=@storia/typescript-sdk,npmVersion=$SDK_VERSION,withSeparateModelsAndApi=true

echo "TypeScript SDK generated successfully in $OUTPUT_DIR_TS"

# --- C# SDK Generation ---
echo "Generating C# client SDK..."
rm -rf $OUTPUT_DIR_CSHARP
npx @openapitools/openapi-generator-cli generate \
    -i "$OPENAPI_SPEC_FILE" \
    -g "csharp-netcore" \
    -o "$OUTPUT_DIR_CSHARP" \
    --additional-properties=packageName=Storia.Sdk,packageVersion=$SDK_VERSION,targetFramework=net8.0

echo "C# SDK generated successfully in $OUTPUT_DIR_CSHARP"

echo "--- SDK Generation Complete ---"
