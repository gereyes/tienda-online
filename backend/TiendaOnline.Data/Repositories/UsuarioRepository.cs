using Microsoft.EntityFrameworkCore;
using TiendaOnline.Business.Auth;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Repositories;

public class UsuarioRepository(TiendaDbContext context) : IUsuarioRepository
{
    public async Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await context.Usuarios
            .AsNoTracking()
            .Include(u => u.Cliente)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<bool> ExisteAdminAsync(CancellationToken cancellationToken)
    {
        return await context.Usuarios.AnyAsync(u => u.Rol == RolUsuario.Admin, cancellationToken);
    }

    public async Task<bool> AgregarAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        context.Usuarios.Add(usuario);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ErroresDeSqlServer.EsValorRepetido(ex))
        {
            // La base decide si el correo está repetido, aunque dos personas se registren al mismo tiempo.
            return false;
        }
    }
}
