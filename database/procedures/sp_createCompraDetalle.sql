CREATE OR ALTER PROCEDURE dbo.sp_createCompraDetalle
    @compra_id INT,
    @articulo_id INT,
    @tienda_id INT,
    @cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @precio DECIMAL(18, 2);

    -- El catalogo solo tiene articulos y tiendas activos
    SELECT @precio = Precio
    FROM CatalogoPorTienda
    WHERE ArticuloId = @articulo_id AND TiendaId = @tienda_id;

    IF @precio IS NULL
    BEGIN
        SELECT 0 AS creado;
        RETURN;
    END

    -- Descuento el stock solo si alcanza
    UPDATE ArticulosTiendas
    SET Stock = Stock - @cantidad
    WHERE ArticuloId = @articulo_id AND TiendaId = @tienda_id AND Stock >= @cantidad;

    IF @@ROWCOUNT = 0
    BEGIN
        SELECT 0 AS creado;
        RETURN;
    END

    INSERT INTO ComprasDetalle (CompraId, ArticuloId, TiendaId, Cantidad, PrecioUnitario)
    VALUES (@compra_id, @articulo_id, @tienda_id, @cantidad, @precio);

    SELECT 1 AS creado;
END
