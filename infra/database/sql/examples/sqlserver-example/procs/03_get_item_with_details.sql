-- File: 03_get_item_with_details.sql
-- Description: Creates a stored procedure to retrieve a single item with all its dynamic field values aggregated into a JSON string.

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='GetItemWithDetails' and xtype='P')
BEGIN
    EXEC('
    CREATE PROCEDURE GetItemWithDetails
        @ItemId UNIQUEIDENTIFIER
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT
            i.Id,
            i.Name,
            i.Sku,
            i.Quantity,
            CustomFields = (
                SELECT
                    fd.Name AS [key],
                    fv.Value AS [value]
                FROM
                    FieldValues AS fv
                JOIN
                    FieldDefinitions AS fd ON fv.FieldDefinitionId = fd.Id
                WHERE
                    fv.EntityId = i.Id
                FOR JSON PATH
            )
        FROM
            Items AS i
        WHERE
            i.Id = @ItemId;
    END
    ');
END;
