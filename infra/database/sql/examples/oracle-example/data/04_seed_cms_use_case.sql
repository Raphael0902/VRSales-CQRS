-- File: 04_seed_cms_use_case.sql
-- Description: Inserts a CMS (Content Management System) use case for Oracle.

-- 1. Create a new EntitySchema for "Blog Posts"
MERGE INTO "EntitySchemas" es
USING (
    SELECT HEXTORAW(REPLACE('11223344-5566-7788-99aa-bbccddeeff00', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", 'BlogPost' AS "Name", 'Schema for articles and posts in the internal CMS.' AS "Description" FROM DUAL
) s ON (es."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "Name", "Description")
    VALUES (s."Id", s."TenantId", s."Name", s."Description");

-- 2. Define the fields for the BlogPost schema
MERGE INTO "FieldDefinitions" fd
USING (
    SELECT HEXTORAW(REPLACE('22334455-6677-8899-aabb-ccddeeff001', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('11223344-5566-7788-99aa-bbccddeeff00', '-', '')) AS "EntitySchemaId", 'Author' AS "Name", 0 AS "Type", 1 AS "IsRequired", NULL AS "OptionsJson", NULL AS "DefaultValue" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('33445566-7788-99aa-bbcc-ddeeff00112', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('11223344-5566-7788-99aa-bbccddeeff00', '-', '')) AS "EntitySchemaId", 'PublishDate' AS "Name", 3 AS "Type", 1 AS "IsRequired", NULL AS "OptionsJson", NULL AS "DefaultValue" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('44556677-8899-aabb-ccdd-eeff0011223', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('11223344-5566-7788-99aa-bbccddeeff00', '-', '')) AS "EntitySchemaId", 'Category' AS "Name", 0 AS "Type", 1 AS "IsRequired", '["Technology", "Corporate", "R&D"]' AS "OptionsJson", NULL AS "DefaultValue" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('55667788-99aa-bbcc-ddee-ff001122334', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('11223344-5566-7788-99aa-bbccddeeff00', '-', '')) AS "EntitySchemaId", 'IsPublished' AS "Name", 4 AS "Type", 1 AS "IsRequired", NULL AS "OptionsJson", '0' AS "DefaultValue" FROM DUAL
) s ON (fd."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "OptionsJson", "DefaultValue")
    VALUES (s."Id", s."TenantId", s."EntitySchemaId", s."Name", s."Type", s."IsRequired", s."OptionsJson", s."DefaultValue");

-- 3. Insert Blog Post Items
MERGE INTO "Items" i
USING (
    SELECT HEXTORAW(REPLACE('66778899-aabb-ccdd-eeff-00112233445', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", 'New Arc Reactor Efficiency Milestones' AS "Name", 'BLOG-2025-01' AS "Sku", 1 AS "Quantity", 0 AS "IsDeleted" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('778899aa-bbcc-ddee-ff00-11223344556', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", 'Stark Industries Announces New Scholarship Program' AS "Name", 'BLOG-2025-02' AS "Sku", 1 AS "Quantity", 0 AS "IsDeleted" FROM DUAL
) s ON (i."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "Name", "Sku", "Quantity", "IsDeleted")
    VALUES (s."Id", s."TenantId", s."Name", s."Sku", s."Quantity", s."IsDeleted");

-- 4. Add Field Values for Blog Posts
MERGE INTO "FieldValues" fv
USING (
    SELECT HEXTORAW(REPLACE('8899aabb-ccdd-eeff-0011-22334455667', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('66778899-aabb-ccdd-eeff-00112233445', '-', '')) AS "EntityId", HEXTORAW(REPLACE('22334455-6677-8899-aabb-ccddeeff001', '-', '')) AS "FieldDefinitionId", 'Tony Stark' AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('99aabbcc-ddee-ff00-1122-33445566778', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('66778899-aabb-ccdd-eeff-00112233445', '-', '')) AS "EntityId", HEXTORAW(REPLACE('33445566-7788-99aa-bbcc-ddeeff00112', '-', '')) AS "FieldDefinitionId", TO_CHAR(TO_TIMESTAMP_TZ('2025-10-28 10:00:00 -05:00', 'YYYY-MM-DD HH24:MI:SS TZH:TZM'), 'YYYY-MM-DD"T"HH24:MI:SS.FFTZH:TZM') AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('aabbccdd-eeff-0011-2233-44556677889', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('66778899-aabb-ccdd-eeff-00112233445', '-', '')) AS "EntityId", HEXTORAW(REPLACE('44556677-8899-aabb-ccdd-eeff0011223', '-', '')) AS "FieldDefinitionId", 'R&D' AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('bbccddeeff-0011-2233-4455-66778899aa', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('66778899-aabb-ccdd-eeff-00112233445', '-', '')) AS "EntityId", HEXTORAW(REPLACE('55667788-99aa-bbcc-ddee-ff001122334', '-', '')) AS "FieldDefinitionId", '1' AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('ccddeeff-0011-2233-4455-66778899aabb', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('778899aa-bbcc-ddee-ff00-11223344556', '-', '')) AS "EntityId", HEXTORAW(REPLACE('22334455-6677-8899-aabb-ccddeeff001', '-', '')) AS "FieldDefinitionId", 'Pepper Potts' AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('ddeeff00-1122-3344-5566-778899aabbcc', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('778899aa-bbcc-ddee-ff00-11223344556', '-', '')) AS "EntityId", HEXTORAW(REPLACE('33445566-7788-99aa-bbcc-ddeeff00112', '-', '')) AS "FieldDefinitionId", TO_CHAR(TO_TIMESTAMP_TZ('2025-10-29 14:30:00 -05:00', 'YYYY-MM-DD HH24:MI:SS TZH:TZM'), 'YYYY-MM-DD"T"HH24:MI:SS.FFTZH:TZM') AS "Value" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('eeff0011-2233-4455-6677-8899aabbccdd', '-', '')) AS "Id", HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId", HEXTORAW(REPLACE('778899aa-bbcc-ddee-ff00-11223344556', '-', '')) AS "EntityId", HEXTORAW(REPLACE('44556677-8899-aabb-ccdd-eeff0011223', '-', '')) AS "FieldDefinitionId", 'Corporate' AS "Value" FROM DUAL
) s ON (fv."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value")
    VALUES (s."Id", s."TenantId", s."EntityId", s."FieldDefinitionId", s."Value");
/
