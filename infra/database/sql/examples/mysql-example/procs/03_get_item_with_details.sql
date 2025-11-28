-- File: 03_get_item_with_details.sql
-- Description: Creates a stored procedure to retrieve an item with its dynamic fields as a JSON object for MySQL.

DELIMITER $$

CREATE PROCEDURE `get_item_with_details`(IN item_uuid CHAR(36))
BEGIN
    SELECT
        i.`Id`,
        i.`Name`,
        i.`Sku`,
        i.`Quantity`,
        (
            SELECT JSON_OBJECTAGG(fd.`Name`, fv.`Value`)
            FROM `FieldValues` AS fv
            JOIN `FieldDefinitions` AS fd ON fv.`FieldDefinitionId` = fd.`Id`
            WHERE fv.`EntityId` = i.`Id`
        ) AS `CustomFields`
    FROM
        `Items` AS i
    WHERE
        i.`Id` = item_uuid;
END$$

DELIMITER ;
