using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Business.Clientes;

public record ClienteResponse(int Id, string Email, string Nombre, string Apellidos, string Direccion);

public record ActualizarClienteRequest(
    [Required, StringLength(100)] string Nombre,
    [Required, StringLength(150)] string Apellidos,
    [Required, StringLength(300)] string Direccion);
