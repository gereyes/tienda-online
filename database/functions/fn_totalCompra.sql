CREATE OR ALTER FUNCTION dbo.fn_totalCompra (@compra_id INT)
RETURNS DECIMAL(18, 2)
AS
BEGIN
    DECLARE @total DECIMAL(18, 2);

    SELECT @total = SUM(Cantidad * PrecioUnitario)
    FROM ComprasDetalle
    WHERE CompraId = @compra_id;

    RETURN @total;
END
