using TiendaOnline.Entities;

namespace TiendaOnline.Business.Auth;

public class AuthService(
    IUsuarioRepository repository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IAuthService
{
    public async Task<SesionResponse?> RegistrarClienteAsync(RegistroRequest request, CancellationToken cancellationToken)
    {
        var usuario = new Usuario
        {
            Email = NormalizarEmail(request.Email),
            PasswordHash = passwordHasher.Hashear(request.Password),
            // El registro público siempre crea clientes, nunca administradores.
            Rol = RolUsuario.Cliente,
            Cliente = new Cliente
            {
                Nombre = request.Nombre.Trim(),
                Apellidos = request.Apellidos.Trim(),
                Direccion = request.Direccion.Trim()
            }
        };

        var agregado = await repository.AgregarAsync(usuario, cancellationToken);
        if (!agregado)
        {
            return null;
        }

        return CrearSesion(usuario);
    }

    public async Task<SesionResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var usuario = await repository.BuscarPorEmailAsync(NormalizarEmail(request.Email), cancellationToken);
        if (usuario is null || !usuario.Activo)
        {
            return null;
        }

        if (!passwordHasher.Verificar(usuario.PasswordHash, request.Password))
        {
            return null;
        }

        return CrearSesion(usuario);
    }

    public async Task CrearAdminInicialAsync(string email, string password, CancellationToken cancellationToken)
    {
        if (await repository.ExisteAdminAsync(cancellationToken))
        {
            return;
        }

        var admin = new Usuario
        {
            Email = NormalizarEmail(email),
            PasswordHash = passwordHasher.Hashear(password),
            Rol = RolUsuario.Admin
        };

        var agregado = await repository.AgregarAsync(admin, cancellationToken);
        if (!agregado)
        {
            throw new InvalidOperationException("El correo del administrador inicial ya pertenece a otro usuario.");
        }
    }

    private SesionResponse CrearSesion(Usuario usuario)
    {
        var token = tokenService.Generar(usuario);
        return new SesionResponse(token.Valor, token.ExpiraEn, usuario.Email, usuario.Rol.ToString());
    }

    private static string NormalizarEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
