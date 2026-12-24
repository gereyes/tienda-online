CREATE OR ALTER VIEW dbo.HistorialCompras
AS
SELECT
    c.Id AS CompraId,
    c.ClienteId,
    c.Fecha,
    dbo.fn_totalCompra(c.Id) AS Total,
    a.Id AS ArticuloId,
    a.Nombre AS Articulo,
    t.Sucursal,
    d.Cantidad,
    d.PrecioUnitario
FROM dbo.Compras c
INNER JOIN dbo.ComprasDetalle d ON d.CompraId = c.Id
INNER JOIN dbo.Articulos a ON a.Id = d.ArticuloId
INNER JOIN dbo.Tiendas t ON t.Id = d.TiendaId
