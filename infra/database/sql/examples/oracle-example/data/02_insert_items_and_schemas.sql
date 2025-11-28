-- File: 02_insert_items_and_schemas.sql
-- Description: Inserts sample data for items and schemas for Oracle.

-- Insert Items
MERGE INTO "Items" i
USING (
    SELECT HEXTORAW(REPLACE('f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", 'Laptop Pro 15' AS "Name", 'LP15-2025' AS "Sku", 50 AS "Quantity" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('g6eebc99-9c0b-4ef8-bb6d-6bb9bd380a17', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", 'Wireless Mouse' AS "Name", 'WM-2025' AS "Sku", 200 AS "Quantity" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('h7eebc99-9c0b-4ef8-bb6d-6bb9bd380a18', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", 'Arc Reactor Core' AS "Name", 'ARC-MK50' AS "Sku", 5 AS "Quantity" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('i8eebc99-9c0b-4ef8-bb6d-6bb9bd380a19', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", 'Vibranium Shield' AS "Name", 'VS-CAP-01' AS "Sku", 1 AS "Quantity" FROM DUAL
) s ON (i."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "Name", "Sku", "Quantity")
    VALUES (s."Id", s."TenantId", s."Name", s."Sku", s."Quantity");

-- Create an EntitySchema for 'Item'
MERGE INTO "EntitySchemas" es
USING (
    SELECT HEXTORAW(REPLACE('j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", 'Item' AS "Name", 'Custom fields for all inventory items.' AS "Description" FROM DUAL
) s ON (es."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "Name", "Description")
    VALUES (s."Id", s."TenantId", s."Name", s."Description");

-- Define custom fields
MERGE INTO "FieldDefinitions" fd
USING (
    SELECT HEXTORAW(REPLACE('k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', '-', '')) AS "EntitySchemaId", 'Color' AS "Name", 0 AS "Type", 0 AS "IsRequired" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('j9eebc99-9c0b-4ef8-bb6d-6bb9bd380a20', '-', '')) AS "EntitySchemaId", 'Warranty (Months)' AS "Name", 1 AS "Type", 1 AS "IsRequired" FROM DUAL
) s ON (fd."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired")
    VALUES (s."Id", s."TenantId", s."EntitySchemaId", s."Name", s."Type", s."IsRequired");

-- Add custom field values
MERGE INTO "FieldValues" fv
USING (
    SELECT HEXTORAW(REPLACE('m3eebc99-9c0b-4ef8-bb6d-6bb9bd380a23', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', '-', '')) AS "EntityId", HEXTORAW(REPLACE('k1eebc99-9c0b-4ef8-bb6d-6bb9bd380a21', '-', '')) AS "FieldDefinitionId", 'Space Gray' AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('n4eebc99-9c0b-4ef8-bb6d-6bb9bd380a24', '-', '')) AS "Id", HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId", HEXTORAW(REPLACE('f5eebc99-9c0b-4ef8-bb6d-6bb9bd380a16', '-', '')) AS "EntityId", HEXTORAW(REPLACE('l2eebc99-9c0b-4ef8-bb6d-6bb9bd380a22', '-', '')) AS "FieldDefinitionId", '24' AS "Value" FROM DUAL
) s ON (fv."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value")
    VALUES (s."Id", s."TenantId", s."EntityId", s."FieldDefinitionId", s."Value");
/
