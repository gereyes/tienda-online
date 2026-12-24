namespace TiendaOnline.Business.Auth;

public interface IAuthService
{
    /// <returns>null si el correo ya está registrado.</returns>
    Task<SesionResponse?> RegistrarClienteAsync(RegistroRequest request, CancellationToken cancellationToken);

    /// <returns>null si el correo o la contraseña no son correctos, o si la cuenta está desactivada.</returns>
    Task<SesionResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    /// <summary>Crea el primer administrador. No hace nada si ya existe uno.</summary>
    Task CrearAdminInicialAsync(string email, string password, CancellationToken cancellationToken);
}
