# Elasticsearch Examples

This directory provides examples related to Elasticsearch as used in the Storia-LITE application for search and audit logging.

## Contents

-   `queries/`: Contains JSON files with Elasticsearch queries. These are structured to demonstrate real-world use cases found in the application's codebase (`src/Infrastructure.Search.Elasticsearch`).
    -   `001_fuzzy_search.json`: Shows a flexible multi-match query with fuzziness, ideal for general-purpose search.
    -   `002_audit_log_filter.json`: Demonstrates a precise, filtered query for searching audit logs.

-   `schema/`: This directory can be used for index mappings and templates.

-   `utils/`: Contains utility scripts, for example, a script to re-index data or to manage index lifecycle policies (ILM).
