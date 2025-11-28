-- File: 03_seed_ecommerce_use_case.sql
-- Description: Inserts a more complex e-commerce product with variants for SQL Server.

-- Tenant IDs from the previous script
-- Vyst Software Tenant ID: a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11

-- 1. Create a new EntitySchema for a "T-Shirt" product
MERGE INTO EntitySchemas AS Target
USING (VALUES
    ('a1b2c3d4-e5f6-7890-1234-567890abcdef', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'E-commerce Product', 'Schema for products with variants like size and color.')
) AS Source (Id, TenantId, Name, Description)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, Name, Description)
    VALUES (Source.Id, Source.TenantId, Source.Name, Source.Description);

-- 2. Define the fields for this new schema
-- A "Color" field that is a dropdown (OptionsJson)
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('b2c3d4e5-f6a7-8901-2345-67890abcdef0', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'a1b2c3d4-e5f6-7890-1234-567890abcdef', 'Color', 0, 1, '["Red", "Green", "Blue", "Black"]') -- Type 0 = Text, IsRequired = 1
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, OptionsJson)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, OptionsJson)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired, Source.OptionsJson);

-- A "Size" field that is also a dropdown
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('c3d4e5f6-a7b8-9012-3456-7890abcdef01', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'a1b2c3d4-e5f6-7890-1234-567890abcdef', 'Size', 0, 1, '["S", "M", "L", "XL"]') -- Type 0 = Text, IsRequired = 1
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, OptionsJson)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, OptionsJson)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired, Source.OptionsJson);

-- A "Material" field
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('d4e5f6a7-b8c9-0123-4567-890abcdef02', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'a1b2c3d4-e5f6-7890-1234-567890abcdef', 'Material', 0, 0, '100% Cotton') -- Type 0 = Text, IsRequired = 0
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, DefaultValue)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, DefaultValue)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired, Source.DefaultValue);

-- 3. Insert a new "T-Shirt" item that will use this schema
MERGE INTO Items AS Target
USING (VALUES
    ('e5f6a7b8-c9d0-1234-5678-90abcdef034', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Official Vyst T-Shirt', 'TS-VYST-01', 150)
) AS Source (Id, TenantId, Name, Sku, Quantity)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, Name, Sku, Quantity)
    VALUES (Source.Id, Source.TenantId, Source.Name, Source.Sku, Source.Quantity);

-- 4. Add the custom field values for the new T-Shirt item
MERGE INTO FieldValues AS Target
USING (VALUES
    ('f6a7b8c9-d0e1-2345-6789-0abcdef045', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'e5f6a7b8-c9d0-1234-5678-90abcdef034', 'b2c3d4e5-f6a7-8901-2345-67890abcdef0', 'Black'),
    ('a7b8c9d0-e1f2-3456-7890-bcdef056789', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'e5f6a7b8-c9d0-1234-5678-90abcdef034', 'c3d4e5f6-a7b8-9012-3456-7890abcdef01', 'L')
) AS Source (Id, TenantId, EntityId, FieldDefinitionId, Value)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntityId, FieldDefinitionId, Value)
    VALUES (Source.Id, Source.TenantId, Source.EntityId, Source.FieldDefinitionId, Source.Value);
