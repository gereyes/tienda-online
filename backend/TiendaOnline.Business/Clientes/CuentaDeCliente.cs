using TiendaOnline.Business.Auth;
using TiendaOnline.Entities;

namespace TiendaOnline.Business.Clientes;

public static class CuentaDeCliente
{
    public static Usuario Crear(RegistroRequest request, IPasswordHasher passwordHasher)
    {
        return new Usuario
        {
            Email = Correo.Normalizar(request.Email),
            PasswordHash = passwordHasher.Hashear(request.Password),
            // Siempre es cliente: por aquí nunca se crean administradores.
            Rol = RolUsuario.Cliente,
            Cliente = new Cliente
            {
                Nombre = request.Nombre.Trim(),
                Apellidos = request.Apellidos.Trim(),
                Direccion = request.Direccion.Trim()
            }
        };
    }
}
