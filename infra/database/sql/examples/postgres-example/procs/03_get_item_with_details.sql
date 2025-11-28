-- File: 03_get_item_with_details.sql
-- Description: Creates a function to retrieve a single item with all its dynamic field values aggregated into a JSON object.

CREATE OR REPLACE FUNCTION get_item_with_details(item_uuid UUID)
RETURNS TABLE (
    "Id" UUID,
    "Name" VARCHAR,
    "Sku" VARCHAR,
    "Quantity" INTEGER,
    "CustomFields" JSONB
) AS $$
BEGIN
    RETURN QUERY
    SELECT
        i."Id",
        i."Name",
        i."Sku",
        i."Quantity",
        (
            SELECT jsonb_object_agg(fd."Name", fv."Value")
            FROM "FieldValues" AS fv
            JOIN "FieldDefinitions" AS fd ON fv."FieldDefinitionId" = fd."Id"
            WHERE fv."EntityId" = i."Id"
        ) AS "CustomFields"
    FROM
        "Items" AS i
    WHERE
        i."Id" = item_uuid;
END;
$$ LANGUAGE plpgsql;
