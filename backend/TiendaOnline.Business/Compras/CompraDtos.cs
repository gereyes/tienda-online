using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Business.Compras;

public record ConfirmarCompraRequest([Required, MinLength(1), MaxLength(100)] List<ArticuloCarrito> Articulos);

public record ArticuloCarrito(int ArticuloId, int TiendaId, [Range(1, 1000)] int Cantidad);

public record ResultadoCompra(int? CompraId, ArticuloCarrito? SinStock);

public record ConfirmacionCompra(int? CompraId, string? Error);

public record CompraConfirmadaResponse(int Id);

public record CompraResponse(int Id, DateTime Fecha, decimal Total, IReadOnlyList<ArticuloComprado> Articulos);

public record ArticuloComprado(int ArticuloId, string Articulo, string Sucursal, int Cantidad, decimal PrecioUnitario);

public record FilaHistorial(
    int CompraId,
    DateTime Fecha,
    decimal Total,
    int ArticuloId,
    string Articulo,
    string Sucursal,
    int Cantidad,
    decimal PrecioUnitario);
