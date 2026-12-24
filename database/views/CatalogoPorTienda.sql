CREATE OR ALTER VIEW dbo.CatalogoPorTienda
AS
SELECT
    a.Id AS ArticuloId,
    a.Codigo,
    a.Nombre,
    a.Descripcion,
    a.Precio,
    a.ImagenUrl,
    t.Id AS TiendaId,
    t.Sucursal,
    at.Stock
FROM dbo.ArticulosTiendas at
INNER JOIN dbo.Articulos a ON a.Id = at.ArticuloId
INNER JOIN dbo.Tiendas t ON t.Id = at.TiendaId
WHERE a.Activo = 1 AND t.Activo = 1
