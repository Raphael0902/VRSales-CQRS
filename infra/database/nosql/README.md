# NoSQL Database Scripts & Configuration

This directory contains all scripts, configurations, and resources related to the NoSQL data stores used in the Storia-LITE application.

## Supported Databases

-   `mongodb/`: Contains setup scripts (for creating indexes), sample data, and query examples for MongoDB. MongoDB is a core part of the application, often used for the Event Store and read models.

-   `elasticsearch/`: Contains setup scripts (for creating index templates) and query examples for Elasticsearch. Elasticsearch is used for the application's Audit Trail, providing powerful search and aggregation capabilities.

-   `examples/`: Contains miscellaneous NoSQL scripts and examples that are not tied to a core, supported database.

Please navigate into the directory for the specific database you are working with and consult its `README.md` for detailed instructions.
