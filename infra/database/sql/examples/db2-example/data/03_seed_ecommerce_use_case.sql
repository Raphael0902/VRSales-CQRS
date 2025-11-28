-- File: 03_seed_ecommerce_use_case.sql
-- Description: Inserts a more complex e-commerce product with variants for DB2.

-- 1. Create a new EntitySchema for an "E-commerce Product"
INSERT INTO "EntitySchemas" ("Id", "TenantId", "Name", "Description") VALUES
(X'a1b2c3d4e5f678901234567890abcdef', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'E-commerce Product', 'Schema for products with variants like size and color.');

-- 2. Define the fields for this new schema
INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "OptionsJson") VALUES
(X'b2c3d4e5f6a78901234567890abcdef0', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'a1b2c3d4e5f678901234567890abcdef', 'Color', 0, 1, '["Red", "Green", "Blue", "Black"]'),
(X'c3d4e5f6a7b8901234567890abcdef01', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'a1b2c3d4e5f678901234567890abcdef', 'Size', 0, 1, '["S", "M", "L", "XL"]');

INSERT INTO "FieldDefinitions" ("Id", "TenantId", "EntitySchemaId", "Name", "Type", "IsRequired", "DefaultValue") VALUES
(X'd4e5f6a7b8c901234567890abcdef02', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'a1b2c3d4e5f678901234567890abcdef', 'Material', 0, 0, '100% Cotton');

-- 3. Insert a new "T-Shirt" item
INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity") VALUES
(X'e5f6a7b8c9d01234567890abcdef034', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'Official Vyst T-Shirt', 'TS-VYST-01', 150);

-- 4. Add the custom field values for the new T-Shirt item
INSERT INTO "FieldValues" ("Id", "TenantId", "EntityId", "FieldDefinitionId", "Value") VALUES
(X'f6a7b8c9d0e1234567890abcdef045', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'e5f6a7b8c9d01234567890abcdef034', X'b2c3d4e5f6a78901234567890abcdef0', 'Black'),
(X'a7b8c9d0e1f234567890bcdef056789', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', X'e5f6a7b8c9d01234567890abcdef034', X'c3d4e5f6a7b8901234567890abcdef01', 'L');
