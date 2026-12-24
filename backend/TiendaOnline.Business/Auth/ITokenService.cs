using TiendaOnline.Entities;

namespace TiendaOnline.Business.Auth;

public interface ITokenService
{
    TokenGenerado Generar(Usuario usuario);
}
