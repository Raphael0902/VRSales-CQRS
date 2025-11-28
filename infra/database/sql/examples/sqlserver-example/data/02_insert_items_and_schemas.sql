-- File: 02_insert_items_and_schemas.sql
-- Description: Inserts sample data for items and defines a custom schema for them.

-- Tenant IDs from the previous script
-- Vyst Software Tenant ID: a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11
-- Stark Industries Tenant ID: b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12

-- Insert Items
MERGE INTO Items AS Target
USING (VALUES
    ('f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Laptop Pro 15', 'LP15-2025', 50),
    ('g6eebc99-9c0b-4ef8-bb6d-6bb9bd380a17', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Wireless Mouse', 'WM-2025', 200),
    ('h7eebc99-9c0b-4ef8-bb6d-6bb9bd380a18', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Arc Reactor Core', 'ARC-MK50', 5),
    ('i8eebc99-9c0b-4ef8-bb6d-6bb9bd380a19', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Vibranium Shield', 'VS-CAP-01', 1)
) AS Source (Id, TenantId, Name, Sku, Quantity)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, Name, Sku, Quantity)
    VALUES (Source.Id, Source.TenantId, Source.Name, Source.Sku, Source.Quantity);

-- Create an EntitySchema for 'Item' for Vyst Software
MERGE INTO EntitySchemas AS Target
USING (VALUES
    ('j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Item', 'Custom fields for all inventory items.')
) AS Source (Id, TenantId, Name, Description)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, Name, Description)
    VALUES (Source.Id, Source.TenantId, Source.Name, Source.Description);

-- Define custom fields for the 'Item' schema
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'Color', 0, 0), -- Type 0 = Text, IsRequired = 0 (false)
    ('l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', 'Warranty (Months)', 1, 1)  -- Type 1 = Number, IsRequired = 1 (true)
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired);

-- Add custom field values for one of the items
MERGE INTO FieldValues AS Target
USING (VALUES
    ('m3eebc99-9c0b-4ef8-bb6d-6bb9bd380a23', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', 'Space Gray'),
    ('n4eebc99-9c0b-4ef8-bb6d-6bb9bd380a24', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', 'l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', '24')
) AS Source (Id, TenantId, EntityId, FieldDefinitionId, Value)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntityId, FieldDefinitionId, Value)
    VALUES (Source.Id, Source.TenantId, Source.EntityId, Source.FieldDefinitionId, Source.Value);
