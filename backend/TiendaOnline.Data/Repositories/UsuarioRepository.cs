using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TiendaOnline.Business.Auth;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Repositories;

public class UsuarioRepository(TiendaDbContext context) : IUsuarioRepository
{
    // Códigos de SQL Server para un valor repetido en un índice o restricción única.
    private const int IndiceUnicoRepetido = 2601;
    private const int RestriccionUnicaRepetida = 2627;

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
        catch (DbUpdateException ex) when (ex.InnerException is SqlException
        {
            Number: IndiceUnicoRepetido or RestriccionUnicaRepetida
        })
        {
            // La base decide si el correo está repetido, aunque dos personas se registren al mismo tiempo.
            return false;
        }
    }
}
