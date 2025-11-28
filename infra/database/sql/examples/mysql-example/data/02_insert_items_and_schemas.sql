-- File: 02_insert_items_and_schemas.sql
-- Description: Inserts sample data for items and defines a custom schema for them for MySQL.

-- Insert Items for Vyst Software
INSERT IGNORE INTO `Items` (`Id`, `TenantId`, `Name`, `Sku`, `Quantity`) VALUES
('f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Laptop Pro 15', 'LP15-2025', 50),
('g6eebc99-9c0b-4ef8-bb6d-6bb9bd380a17', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Wireless Mouse', 'WM-2025', 200);

-- Insert Items for Stark Industries
INSERT IGNORE INTO `Items` (`Id`, `TenantId`, `Name`, `Sku`, `Quantity`) VALUES
('h7eebc99-9c0b-4ef8-bb6d-6bb9bd380a18', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Arc Reactor Core', 'ARC-MK50', 5),
('i8eebc99-9c0b-4ef8-bb6d-6bb9bd380a19', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Vibranium Shield', 'VS-CAP-01', 1);

-- Create an EntitySchema for 'Item' for Vyst Software
INSERT IGNORE INTO `EntitySchemas` (`Id`, `TenantId`, `Name`, `Description`) VALUES
('j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Item', 'Custom fields for all inventory items.');

-- Define some custom fields for the 'Item' schema
INSERT IGNORE INTO `FieldDefinitions` (`Id`, `TenantId`, `EntitySchemaId`, `Name`, `Type`, `IsRequired`) VALUES
('k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'Color', 0, 0), -- Type 0 = Text
('l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'Warranty (Months)', 1, 1); -- Type 1 = Number

-- Add custom field values for one of the items
INSERT IGNORE INTO `FieldValues` (`Id`, `TenantId`, `EntityId`, `FieldDefinitionId`, `Value`) VALUES
('m3eebc99-9c0b-4ef8-bb6d-6bb9bd380a23', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', 'Space Gray'),
('n4eebc99-9c0b-4ef8-bb6d-6bb9bd380a24', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', '24');
