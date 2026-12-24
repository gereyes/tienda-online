using Microsoft.EntityFrameworkCore;
using TiendaOnline.Business.Tiendas;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Repositories;

public class TiendaRepository(TiendaDbContext context) : ITiendaRepository
{
    public async Task<IReadOnlyList<Tienda>> ListarActivasAsync(CancellationToken cancellationToken)
    {
        return await context.Tiendas
            .AsNoTracking()
            .Where(t => t.Activo)
            .OrderBy(t => t.Sucursal)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tienda?> BuscarActivaAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Tiendas.FirstOrDefaultAsync(t => t.Id == id && t.Activo, cancellationToken);
    }

    public void Agregar(Tienda tienda)
    {
        context.Tiendas.Add(tienda);
    }

    public async Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
