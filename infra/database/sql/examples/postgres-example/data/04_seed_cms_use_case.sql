-- File: 04_seed_cms_use_case.sql
-- Description: Inserts a CMS (Content Management System) use case with blog posts.

-- Tenant IDs from the previous script
-- Stark Industries Tenant ID: b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12

-- 1. Create a new EntitySchema for "Blog Posts" for the Stark Industries tenant
INSERT INTO "EntitySchemas" ("Id", "TenantId", "Name", "Description") VALUES
('11223344-5566-7788-99aa-bbccddeeff00', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'BlogPost', 'Schema for articles and posts in the internal CMS.')
ON CONFLICT ("Id") DO NOTHING;

-- 2. Define the fields for the BlogPost schema
-- "Author" field (Text)
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired") VALUES
('22334455-6677-8899-aabb-ccddeeff001', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'Author', 0, TRUE) -- Type 0 = Text
ON CONFLICT ("Id") DO NOTHING;

-- "PublishDate" field (Date)
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired") VALUES
('33445566-7788-99aa-bbcc-ddeeff00112', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'PublishDate', 3, TRUE) -- Type 3 = DateTime
ON CONFLICT ("Id") DO NOTHING;

-- "Category" field (Dropdown)
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "OptionsJson") VALUES
('44556677-8899-aabb-ccdd-eeff0011223', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'Category', 0, TRUE, '["Technology", "Corporate", "R&D"]')
ON CONFLICT ("Id") DO NOTHING;

-- "IsPublished" field (Boolean)
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "DefaultValue") VALUES
('55667788-99aa-bbcc-ddee-ff001122334', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'IsPublished', 4, TRUE, 'false') -- Type 4 = Boolean
ON CONFLICT ("Id") DO NOTHING;

-- 3. In this case, we'll re-use the "Items" table to store the blog posts.
-- This demonstrates that the dynamic schema can be applied to any core entity.
INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity", "IsDeleted") VALUES
('66778899-aabb-ccdd-eeff-00112233445', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'New Arc Reactor Efficiency Milestones', 'BLOG-2025-01', 1, FALSE),
('778899aa-bbcc-ddee-ff00-11223344556', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Stark Industries Announces New Scholarship Program', 'BLOG-2025-02', 1, FALSE)
ON CONFLICT ("Id") DO NOTHING;

-- 4. Add the custom field values for the blog posts
-- Post 1
INSERT INTO "FieldValues" ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value") VALUES
('8899aabb-ccdd-eeff-0011-22334455667', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '22334455-6677-8899-aabb-ccddeeff001', 'Tony Stark'),
('99aabbcc-ddee-ff00-1122-33445566778', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '33445566-7788-99aa-bbcc-ddeeff00112', '2025-10-28T10:00:00Z'),
('aabbccdd-eeff-0011-2233-44556677889', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '44556677-8899-aabb-ccdd-eeff0011223', 'R&D'),
('bbccddeeff-0011-2233-4455-66778899aa', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '55667788-99aa-bbcc-ddee-ff001122334', 'true')
ON CONFLICT ("Id") DO NOTHING;

-- Post 2
INSERT INTO "FieldValues" ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value") VALUES
('ccddeeff-0011-2233-4455-66778899aabb', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '22334455-6677-8899-aabb-ccddeeff001', 'Pepper Potts'),
('ddeeff00-1122-3344-5566-778899aabbcc', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '33445566-7788-99aa-bbcc-ddeeff00112', '2025-10-29T14:30:00Z'),
('eeff0011-2233-4455-6677-8899aabbccdd', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '44556677-8899-aabb-ccdd-eeff0011223', 'Corporate')
ON CONFLICT ("Id") DO NOTHING;
