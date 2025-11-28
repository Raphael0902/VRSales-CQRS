-- File: 03_get_item_with_details.sql
-- Description: Creates a procedure to retrieve an item with its dynamic fields for DB2.

CREATE OR REPLACE PROCEDURE GET_ITEM_WITH_DETAILS (
    IN p_item_id VARCHAR(36) FOR BIT DATA
)
DYNAMIC RESULT SETS 1
LANGUAGE SQL
BEGIN
    DECLARE c1 CURSOR WITH RETURN TO CALLER FOR
        SELECT
            i."Id",
            i."Name",
            i."Sku",
            i."Quantity",
            (
                SELECT JSON_OBJECT(
                    'CustomFields' VALUE JSON_ARRAYAGG(
                        JSON_OBJECT(fd."Name" VALUE fv."Value")
                    )
                )
                FROM "FieldValues" fv
                JOIN "FieldDefinitions" fd ON fv."FieldDefinitionId" = fd."Id"
                WHERE fv."EntityId" = i."Id"
            ) AS "CustomFields"
        FROM
            "Items" i
        WHERE
            i."Id" = p_item_id;

    OPEN c1;
END@
