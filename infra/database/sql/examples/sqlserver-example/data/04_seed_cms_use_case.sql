-- File: 04_seed_cms_use_case.sql
-- Description: Inserts a CMS (Content Management System) use case with blog posts for SQL Server.

-- Tenant IDs from the previous script
-- Stark Industries Tenant ID: b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12

-- 1. Create a new EntitySchema for "Blog Posts" for the Stark Industries tenant
MERGE INTO EntitySchemas AS Target
USING (VALUES
    ('11223344-5566-7788-99aa-bbccddeeff00', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'BlogPost', 'Schema for articles and posts in the internal CMS.')
) AS Source (Id, TenantId, Name, Description)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, Name, Description)
    VALUES (Source.Id, Source.TenantId, Source.Name, Source.Description);

-- 2. Define the fields for the BlogPost schema
-- "Author" field (Text)
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('22334455-6677-8899-aabb-ccddeeff001', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'Author', 0, 1) -- Type 0 = Text, IsRequired = 1
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired);

-- "PublishDate" field (Date)
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('33445566-7788-99aa-bbcc-ddeeff00112', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'PublishDate', 3, 1) -- Type 3 = DateTime, IsRequired = 1
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired);

-- "Category" field (Dropdown)
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('44556677-8899-aabb-ccdd-eeff0011223', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'Category', 0, 1, '["Technology", "Corporate", "R&D"]')
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, OptionsJson)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, OptionsJson)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired, Source.OptionsJson);

-- "IsPublished" field (Boolean)
MERGE INTO FieldDefinitions AS Target
USING (VALUES
    ('55667788-99aa-bbcc-ddee-ff001122334', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'IsPublished', 4, 1, 'false') -- Type 4 = Boolean, IsRequired = 1
) AS Source (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, DefaultValue)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntitySchemaId, Name, Type, IsRequired, DefaultValue)
    VALUES (Source.Id, Source.TenantId, Source.EntitySchemaId, Source.Name, Source.Type, Source.IsRequired, Source.DefaultValue);

-- 3. In this case, we'll re-use the "Items" table to store the blog posts.
MERGE INTO Items AS Target
USING (VALUES
    ('66778899-aabb-ccdd-eeff-00112233445', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'New Arc Reactor Efficiency Milestones', 'BLOG-2025-01', 1, 0),
    ('778899aa-bbcc-ddee-ff00-11223344556', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Stark Industries Announces New Scholarship Program', 'BLOG-2025-02', 1, 0)
) AS Source (Id, TenantId, Name, Sku, Quantity, IsDeleted)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, Name, Sku, Quantity, IsDeleted)
    VALUES (Source.Id, Source.TenantId, Source.Name, Source.Sku, Source.Quantity, Source.IsDeleted);

-- 4. Add the custom field values for the blog posts
-- Post 1
MERGE INTO FieldValues AS Target
USING (VALUES
    ('8899aabb-ccdd-eeff-0011-22334455667', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '22334455-6677-8899-aabb-ccddeeff001', 'Tony Stark'),
    ('99aabbcc-ddee-ff00-1122-33445566778', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '33445566-7788-99aa-bbcc-ddeeff00112', '2025-10-28T10:00:00Z'),
    ('aabbccdd-eeff-0011-2233-44556677889', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '44556677-8899-aabb-ccdd-eeff0011223', 'R&D'),
    ('bbccddeeff-0011-2233-4455-66778899aa', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '55667788-99aa-bbcc-ddee-ff001122334', 'true')
) AS Source (Id, TenantId, EntityId, FieldDefinitionId, Value)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntityId, FieldDefinitionId, Value)
    VALUES (Source.Id, Source.TenantId, Source.EntityId, Source.FieldDefinitionId, Source.Value);

-- Post 2
MERGE INTO FieldValues AS Target
USING (VALUES
    ('ccddeeff-0011-2233-4455-66778899aabb', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '22334455-6677-8899-aabb-ccddeeff001', 'Pepper Potts'),
    ('ddeeff00-1122-3344-5566-778899aabbcc', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '33445566-7788-99aa-bbcc-ddeeff00112', '2025-10-29T14:30:00Z'),
    ('eeff0011-2233-4455-6677-8899aabbccdd', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '44556677-8899-aabb-ccdd-eeff0011223', 'Corporate')
) AS Source (Id, TenantId, EntityId, FieldDefinitionId, Value)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, EntityId, FieldDefinitionId, Value)
    VALUES (Source.Id, Source.TenantId, Source.EntityId, Source.FieldDefinitionId, Source.Value);
