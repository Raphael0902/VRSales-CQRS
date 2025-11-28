# Elasticsearch Configuration for Storia-LITE

This directory contains configuration scripts for setting up and interacting with Elasticsearch. In Storia-LITE, Elasticsearch is primarily used for the Audit Trail, providing a powerful, scalable, and searchable store for audit log events.

## Directory Structure

-   `setup/`: Contains scripts for the initial setup.
    -   `01-index-templates.json`: A JSON file containing Index Template definitions. These templates are applied to Elasticsearch to automatically configure new indices as they are created (e.g., when the first audit log of the day is created). The template defines mappings, settings, and aliases.
-   `ready-to-use/`: This directory is not typically used for Elasticsearch in the same way as for transactional databases. Seeding is usually done by the application itself as it generates audit events.
-   `examples/`:
    - `sample-queries.json`: Contains sample Elasticsearch queries to demonstrate how to search and aggregate the audit log data.

## How to Use

### Initial Setup

To apply the index templates to your Elasticsearch cluster, you can use `curl` or any other HTTP client to send the contents of the `.json` file to the `/_index_template` API endpoint.

```bash
curl -X PUT "http://<elasticsearch_host>:9200/_index_template/storia_audit_log_template" \
     -H "Content-Type: application/json" \
     --data-binary "@setup/01-index-templates.json"
```

This command only needs to be run once. The template will then be applied to any new index that matches its `index_patterns`.

### Verifying the Template

You can verify that the template was created correctly by running:
```bash
curl "http://<elasticsearch_host>:9200/_index_template/storia_audit_log_template"
```
