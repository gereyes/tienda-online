using Microsoft.EntityFrameworkCore;
using TiendaOnline.Business.Clientes;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Repositories;

public class ClienteRepository(TiendaDbContext context) : IClienteRepository
{
    public async Task<IReadOnlyList<Cliente>> ListarActivosAsync(CancellationToken cancellationToken)
    {
        return await context.Clientes
            .AsNoTracking()
            .Include(c => c.Usuario)
            .Where(c => c.Usuario.Activo)
            .OrderBy(c => c.Apellidos)
            .ThenBy(c => c.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cliente?> BuscarActivoAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Clientes
            .Include(c => c.Usuario)
            .FirstOrDefaultAsync(c => c.Id == id && c.Usuario.Activo, cancellationToken);
    }

    public async Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
