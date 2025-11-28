#!/bin/sh

# Wait for Vault to be available
until $(curl --output /dev/null --silent --head --fail http://vault:8200/v1/sys/health); do
    printf '.'
    sleep 1
done

# Set the VAULT_ADDR and VAULT_TOKEN for the script's execution context
export VAULT_ADDR='http://vault:8200'
export VAULT_TOKEN='root'

# Enable the Key/Value v2 secrets engine at the path 'secret'
vault secrets enable -path=secret kv-v2

# Write the application secrets to the Vault
vault kv put secret/storia-lite/api \
    ConnectionStrings__DefaultConnection='Server=mssql-db;Database=storia;User=sa;Password=yourStrong(!)Password;TrustServerCertificate=True;' \
    JwtSettings__Secret='a-super-secret-key-that-is-at-least-32-bytes-long-for-hs256' \
    JwtSettings__Issuer='storia-lite' \
    JwtSettings__Audience='storia-lite-clients'

echo "Vault initialized and secrets written."