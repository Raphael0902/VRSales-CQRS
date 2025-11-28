-- File: 04_seed_cms_use_case.sql
-- Description: Inserts a CMS (Content Management System) use case with blog posts for MySQL.

-- 1. Create a new EntitySchema for "Blog Posts" for the Stark Industries tenant
INSERT IGNORE INTO `EntitySchemas` (`Id`, `TenantId`, `Name`, `Description`) VALUES
('11223344-5566-7788-99aa-bbccddeeff00', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'BlogPost', 'Schema for articles and posts in the internal CMS.');

-- 2. Define the fields for the BlogPost schema
INSERT IGNORE INTO `FieldDefinitions` (`Id`, `TenantId`, `EntitySchemaId`, `Name`, `Type`, `IsRequired`, `OptionsJson`, `DefaultValue`) VALUES
('22334455-6677-8899-aabb-ccddeeff001', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'Author', 0, 1, NULL, NULL),
('33445566-7788-99aa-bbcc-ddeeff00112', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'PublishDate', 3, 1, NULL, NULL),
('44556677-8899-aabb-ccdd-eeff0011223', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'Category', 0, 1, '["Technology", "Corporate", "R&D"]', NULL),
('55667788-99aa-bbcc-ddee-ff001122334', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '11223344-5566-7788-99aa-bbccddeeff00', 'IsPublished', 4, 1, NULL, '0');

-- 3. Re-use the "Items" table to store the blog posts.
INSERT IGNORE INTO `Items` (`Id`, `TenantId`, `Name`, `Sku`, `Quantity`, `IsDeleted`) VALUES
('66778899-aabb-ccdd-eeff-00112233445', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'New Arc Reactor Efficiency Milestones', 'BLOG-2025-01', 1, 0),
('778899aa-bbcc-ddee-ff00-11223344556', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Stark Industries Announces New Scholarship Program', 'BLOG-2025-02', 1, 0);

-- 4. Add the custom field values for the blog posts
-- Post 1
INSERT IGNORE INTO `FieldValues` (`Id`, `TenantId`, `EntityId`, `FieldDefinitionId`, `Value`) VALUES
('8899aabb-ccdd-eeff-0011-22334455667', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '22334455-6677-8899-aabb-ccddeeff001', 'Tony Stark'),
('99aabbcc-ddee-ff00-1122-33445566778', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '33445566-7788-99aa-bbcc-ddeeff00112', '2025-10-28 10:00:00'),
('aabbccdd-eeff-0011-2233-44556677889', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '44556677-8899-aabb-ccdd-eeff0011223', 'R&D'),
('bbccddeeff-0011-2233-4455-66778899aa', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '66778899-aabb-ccdd-eeff-00112233445', '55667788-99aa-bbcc-ddee-ff001122334', '1');

-- Post 2
INSERT IGNORE INTO `FieldValues` (`Id`, `TenantId`, `EntityId`, `FieldDefinitionId`, `Value`) VALUES
('ccddeeff-0011-2233-4455-66778899aabb', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '22334455-6677-8899-aabb-ccddeeff001', 'Pepper Potts'),
('ddeeff00-1122-3344-5566-778899aabbcc', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '33445566-7788-99aa-bbcc-ddeeff00112', '2025-10-29 14:30:00'),
('eeff0011-2233-4455-6677-8899aabbccdd', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '778899aa-bbcc-ddee-ff00-11223344556', '44556677-8899-aabb-ccdd-eeff0011223', 'Corporate');
