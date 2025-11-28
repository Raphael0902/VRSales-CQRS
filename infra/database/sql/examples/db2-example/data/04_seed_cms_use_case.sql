-- File: 04_seed_cms_use_case.sql
-- Description: Inserts a CMS (Content Management System) use case with blog posts for DB2.

-- 1. Create a new EntitySchema for "Blog Posts"
INSERT INTO "EntitySchemas" ("Id", "TenantId", "Name", "Description") VALUES
(X'112233445566778899aabbccddeeff00', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'BlogPost', 'Schema for articles and posts in the internal CMS.');

-- 2. Define the fields for the BlogPost schema
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "OptionsJson", "DefaultValue") VALUES
(X'2233445566778899aabbccddeeff001', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'112233445566778899aabbccddeeff00', 'Author', 0, 1, NULL, NULL),
(X'33445566778899aabbccddeeff00112', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'112233445566778899aabbccddeeff00', 'PublishDate', 3, 1, NULL, NULL),
(X'445566778899aabbccddeeff0011223', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'112233445566778899aabbccddeeff00', 'Category', 0, 1, '["Technology", "Corporate", "R&D"]', NULL),
(X'5566778899aabbccddeeff001122334', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'112233445566778899aabbccddeeff00', 'IsPublished', 4, 1, NULL, '0');

-- 3. Re-use the "Items" table to store the blog posts.
INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity", "IsDeleted") VALUES
(X'66778899aabbccddeeff00112233445', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'New Arc Reactor Efficiency Milestones', 'BLOG-2025-01', 1, 0),
(X'778899aabbccddeeff0011223344556', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'Stark Industries Announces New Scholarship Program', 'BLOG-2025-02', 1, 0);

-- 4. Add the custom field values for the blog posts
INSERT INTO "FieldValues" ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value") VALUES
(X'8899aabbccddeeff001122334455667', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'66778899aabbccddeeff00112233445', X'2233445566778899aabbccddeeff001', 'Tony Stark'),
(X'99aabbccddeeff00112233445566778', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'66778899aabbccddeeff00112233445', X'33445566778899aabbccddeeff00112', '2025-10-28 10:00:00'),
(X'aabbccddeeff0011223344556677889', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'66778899aabbccddeeff00112233445', X'445566778899aabbccddeeff0011223', 'R&D'),
(X'bbccddeeff00112233445566778899aa', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'66778899aabbccddeeff00112233445', X'5566778899aabbccddeeff001122334', '1'),
(X'ccddeeff00112233445566778899aabb', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'778899aabbccddeeff0011223344556', X'2233445566778899aabbccddeeff001', 'Pepper Potts'),
(X'ddeeff00112233445566778899aabbcc', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'778899aabbccddeeff0011223344556', X'33445566778899aabbccddeeff00112', '2025-10-29 14:30:00'),
(X'eeff00112233445566778899aabbccdd', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', X'778899aabbccddeeff0011223344556', X'445566778899aabbccddeeff0011223', 'Corporate');
