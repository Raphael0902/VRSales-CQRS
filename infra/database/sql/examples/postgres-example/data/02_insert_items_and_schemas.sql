-- File: 02_insert_items_and_schemas.sql
-- Description: Inserts sample data for items and defines a custom schema for them.

-- Tenant IDs from the previous script
-- Vyst Software Tenant ID: a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11
-- Stark Industries Tenant ID: b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12

-- Insert Items for Vyst Software
INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity") VALUES
('f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Laptop Pro 15', 'LP15-2025', 50),
('g6eebc99-9c0b-4ef8-bb6d-6bb9bd380a17', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Wireless Mouse', 'WM-2025', 200)
ON CONFLICT ("Id") DO NOTHING;

-- Insert Items for Stark Industries
INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity") VALUES
('h7eebc99-9c0b-4ef8-bb6d-6bb9bd380a18', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Arc Reactor Core', 'ARC-MK50', 5),
('i8eebc99-9c0b-4ef8-bb6d-6bb9bd380a19', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Vibranium Shield', 'VS-CAP-01', 1)
ON CONFLICT ("Id") DO NOTHING;

-- Create an EntitySchema for 'Item' for Vyst Software
INSERT INTO "EntitySchemas" ("Id", "TenantId", "Name", "Description") VALUES
('j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Item', 'Custom fields for all inventory items.')
ON CONFLICT ("Id") DO NOTHING;

-- Define some custom fields for the 'Item' schema
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired") VALUES
('k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'Color', 0, FALSE), -- Type 0 = Text
('l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'Warranty (Months)', 1, TRUE) -- Type 1 = Number
ON CONFLICT ("Id") DO NOTHING;

-- Add custom field values for one of the items
INSERT INTO "FieldValues" ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value") VALUES
('m3eebc99-9c0b-4ef8-bb6d-6bb9bd380a23', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', 'Space Gray'),
('n4eebc99-9c0b-4ef8-bb6d-6bb9bd380a24', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', '24')
ON CONFLICT ("Id") DO NOTHING;
