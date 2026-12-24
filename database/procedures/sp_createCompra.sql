CREATE OR ALTER PROCEDURE dbo.sp_createCompra
    @cliente_id INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Compras (ClienteId)
    VALUES (@cliente_id);

    -- Regreso el id de la compra creada
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS id;
END
