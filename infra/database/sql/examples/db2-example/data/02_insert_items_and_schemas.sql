-- File: 02_insert_items_and_schemas.sql
-- Description: Inserts sample data for items and schemas for DB2.

-- Insert Items
INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity") VALUES
(X'f5eebc999c0b4ef8bb6d6bb9bd380a16', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'Laptop Pro 15', 'LP15-2025', 50),
(X'g6eebc999c0b4ef8bb6d6bb9bd380a17', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'Wireless Mouse', 'WM-2025', 200),
(X'h7eebc999c0b4ef8bb6d6bb9bd380a18', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'Arc Reactor Core', 'ARC-MK50', 5),
(X'i8eebc999c0b4ef8bb6d6bb9bd380a19', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'Vibranium Shield', 'VS-CAP-01', 1);

-- Create an EntitySchema for 'Item'
INSERT INTO "EntitySchemas" ("Id", "TenantId", "Name", "Description") VALUES
(X'j9eebc999c0b4ef8bb6d6bb9bd380a20', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'Item', 'Custom fields for all inventory items.');

-- Define custom fields
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired") VALUES
(X'k1eebc999c0b4ef8bb6d6bb9bd380a21', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'j9eebc999c0b4ef8bb6d6bb9bd380a20', 'Color', 0, 0),
(X'l2eebc999c0b4ef8bb6d6bb9bd380a22', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'j9eebc999c0b4ef8bb6d6bb9bd380a20', 'Warranty (Months)', 1, 1);

-- Add custom field values
INSERT INTO "FieldValues" ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value") VALUES
(X'm3eebc999c0b4ef8bb6d6bb9bd380a23', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'f5eebc999c0b4ef8bb6d6bb9bd380a16', X'k1eebc999c0b4ef8bb6d6bb9bd380a21', 'Space Gray'),
(X'n4eebc999c0b4ef8bb6d6bb9bd380a24', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'f5eebc999c0b4ef8bb6d6bb9bd380a16', X'l2eebc999c0b4ef8bb6d6bb9bd380a22', '24');
