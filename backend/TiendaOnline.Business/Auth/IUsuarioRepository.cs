using TiendaOnline.Entities;

namespace TiendaOnline.Business.Auth;

public interface IUsuarioRepository
{
    /// <summary>Trae también los datos del cliente, si los tiene.</summary>
    Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancellationToken);

    Task<bool> ExisteAdminAsync(CancellationToken cancellationToken);

    /// <returns>false si el correo ya está registrado.</returns>
    Task<bool> AgregarAsync(Usuario usuario, CancellationToken cancellationToken);
}
