FROM hashicorp/vault:latest

# Copy the initialization script and grant execute permissions
COPY ../../init-vault.sh /init-vault.sh
RUN chmod +x /init-vault.sh

# Set the entrypoint to run the script
ENTRYPOINT ["/init-vault.sh"]