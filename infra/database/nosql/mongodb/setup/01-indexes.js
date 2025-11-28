/*
 * =================================================================
 *  MongoDB Index Setup for Storia-LITE
 *  Version: 1.0
 *  Description: This script creates essential indexes on the MongoDB
 *               collections to ensure optimal query performance.
 *               It's designed to be idempotent.
 * =================================================================
 */

// Switch to the desired database.
// The database name should be replaced with the actual database used by the application.
// For example: use('StoriaLITE_Events');
// If you are running this script with a connection string that already specifies the db,
// this line might not be strictly necessary, but it's good practice.
// db = db.getSiblingDB('YourDatabaseName');

print("Starting index creation for Storia-LITE collections.");

/*
 * EventStore Collection
 * The EventStore is queried frequently by AggregateId to retrieve event streams.
 * An index on `AggregateId` is critical for performance. A compound index
 * with `Version` can also speed up fetching specific event ranges.
 */
db.getCollection('EventStore').createIndex(
    { "AggregateId": 1 },
    { name: "IX_EventStore_AggregateId" }
);

db.getCollection('EventStore').createIndex(
    { "AggregateId": 1, "Version": 1 },
    { name: "UK_EventStore_AggregateId_Version", unique: true }
);

print("Indexes for 'EventStore' created successfully.");

/*
 * Snapshots Collection
 * Snapshots are looked up directly by AggregateId.
 */
db.getCollection('Snapshots').createIndex(
    { "AggregateId": 1 },
    { name: "UK_Snapshots_AggregateId", unique: true }
);

print("Indexes for 'Snapshots' created successfully.");


/*
 * Items Read Model Collection (Example)
 * If read models are stored in MongoDB, they need indexes too.
 * For example, an `Items` collection would be queried by SKU and TenantId.
 */
db.getCollection('Items').createIndex(
    { "TenantId": 1, "Sku": 1 },
    { name: "UK_Items_TenantId_Sku", unique: true }
);

print("Indexes for 'Items' read model created successfully.");


print("Index creation process complete.");
