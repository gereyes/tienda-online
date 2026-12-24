using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Business.Articulos;

public record ArticuloResponse(
    int Id,
    string Codigo,
    string Nombre,
    string Descripcion,
    decimal Precio,
    string? ImagenUrl,
    IReadOnlyList<ExistenciaResponse> Existencias);

public record ExistenciaResponse(int TiendaId, string Sucursal, int Stock, DateTime Fecha);

public record GuardarArticuloRequest(
    [Required, StringLength(50)] string Codigo,
    [Required, StringLength(150)] string Nombre,
    [Required, StringLength(1000)] string Descripcion,
    [Range(typeof(decimal), "0.01", "9999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    decimal Precio);

public record GuardarExistenciaRequest([Range(0, 1_000_000)] int Stock);
