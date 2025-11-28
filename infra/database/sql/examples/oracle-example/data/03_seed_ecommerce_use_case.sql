-- File: 03_seed_ecommerce_use_case.sql
-- Description: Inserts a more complex e-commerce product with variants for Oracle.

-- 1. Create a new EntitySchema for an "E-commerce Product"
MERGE INTO "EntitySchemas" es
USING (
    SELECT HEXTORAW(REPLACE('a1b2c3d4-e5f6-7890-1234-567890abcdef', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", 'E-commerce Product' AS "Name", 'Schema for products with variants like size and color.' AS "Description" FROM DUAL
) s ON (es."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "Name", "Description")
    VALUES (s."Id", s."TenantId", s."Name", s."Description");

-- 2. Define the fields for this new schema
MERGE INTO "FieldDefinitions" fd
USING (
    SELECT HEXTORAW(REPLACE('b2c3d4e5-f6a7-8901-2345-67890abcdef0', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('a1b2c3d4-e5f6-7890-1234-567890abcdef', '-', '')) AS "EntitySchemaId", 'Color' AS "Name", 0 AS "Type", 1 AS "IsRequired", '["Red", "Green", "Blue", "Black"]' AS "OptionsJson" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('c3d4e5f6-a7b8-9012-3456-7890abcdef01', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('a1b2c3d4-e5f6-7890-1234-567890abcdef', '-', '')) AS "EntitySchemaId", 'Size' AS "Name", 0 AS "Type", 1 AS "IsRequired", '["S", "M", "L", "XL"]' AS "OptionsJson" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('d4e5f6a7-b8c9-0123-4567-890abcdef02', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('a1b2c3d4-e5f6-7890-1234-567890abcdef', '-', '')) AS "EntitySchemaId", 'Material' AS "Name", 0 AS "Type", 0 AS "IsRequired", '100% Cotton' AS "DefaultValue" FROM DUAL
) s ON (fd."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "OptionsJson", "DefaultValue")
    VALUES (s."Id", s."TenantId", s."EntitySchemaId", s."Name", s."Type", s."IsRequired", s."OptionsJson", s."DefaultValue");

-- 3. Insert a new "T-Shirt" item
MERGE INTO "Items" i
USING (
    SELECT HEXTORAW(REPLACE('e5f6a7b8-c9d0-1234-5678-90abcdef034', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", 'Official Vyst T-Shirt' AS "Name", 'TS-VYST-01' AS "Sku", 150 AS "Quantity" FROM DUAL
) s ON (i."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "Name", "Sku", "Quantity")
    VALUES (s."Id", s."TenantId", s."Name", s."Sku", s."Quantity");

-- 4. Add the custom field values for the new T-Shirt item
MERGE INTO "FieldValues" fv
USING (
    SELECT HEXTORAW(REPLACE('f6a7b8c9-d0e1-2345-6789-0abcdef045', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('e5f6a7b8-c9d0-1234-5678-90abcdef034', '-', '')) AS "EntityId", HEXTORAW(REPLACE('b2c3d4e5-f6a7-8901-2345-67890abcdef0', '-', '')) AS "FieldDefinitionId", 'Black' AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('a7b8c9d0-e1f2-3456-7890-bcdef056789', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('e5f6a7b8-c9d0-1234-5678-90abcdef034', '-', '')) AS "EntityId", HEXTORAW(REPLACE('c3d4e5f6-a7b8-9012-3456-7890abcdef01', '-', '')) AS "FieldDefinitionId", 'L' AS "Value" FROM DUAL
) s ON (fv."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value")
    VALUES (s."Id", s."TenantId", s."EntityId", s."FieldDefinitionId", s."Value");
/
