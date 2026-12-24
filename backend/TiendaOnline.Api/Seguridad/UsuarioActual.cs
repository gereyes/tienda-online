using System.Security.Claims;

namespace TiendaOnline.Api.Seguridad;

public static class UsuarioActual
{
    // El Id sale del token, no de la URL: así nadie puede usar el de otro cliente.
    public static int ObtenerClienteId(this ClaimsPrincipal usuario)
    {
        return int.Parse(usuario.FindFirstValue(ClaimsPersonalizados.ClienteId)!);
    }
}
