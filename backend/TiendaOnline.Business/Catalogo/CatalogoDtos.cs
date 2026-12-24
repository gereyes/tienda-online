namespace TiendaOnline.Business.Catalogo;

public record ArticuloEnCatalogo(
    int ArticuloId,
    string Codigo,
    string Nombre,
    string Descripcion,
    decimal Precio,
    string? ImagenUrl,
    int TiendaId,
    string Sucursal,
    int Stock);
