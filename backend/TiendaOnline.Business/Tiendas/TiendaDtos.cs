using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Business.Tiendas;

public record TiendaResponse(int Id, string Sucursal, string Direccion);

public record GuardarTiendaRequest(
    [Required, StringLength(100)] string Sucursal,
    [Required, StringLength(300)] string Direccion);
