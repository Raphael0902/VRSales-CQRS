-- File: 03_get_item_with_details.sql
-- Description: Creates a function to retrieve an item with its dynamic fields as a JSON object for Oracle.

CREATE OR REPLACE FUNCTION get_item_with_details (
    p_item_id IN RAW
) RETURN SYS_REFCURSOR
AS
    p_result SYS_REFCURSOR;
BEGIN
    OPEN p_result FOR
        SELECT
            i."Id",
            i."Name",
            i."Sku",
            i."Quantity",
            (
                SELECT JSON_OBJECTAGG(fd."Name" VALUE fv."Value")
                FROM "FieldValues" fv
                JOIN "FieldDefinitions" fd ON fv."FieldDefinitionId" = fd."Id"
                WHERE fv."EntityId" = i."Id"
            ) AS "CustomFields"
        FROM
            "Items" i
        WHERE
            i."Id" = p_item_id;
    RETURN p_result;
END;
/
