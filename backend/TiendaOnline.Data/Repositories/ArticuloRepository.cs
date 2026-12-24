using Microsoft.EntityFrameworkCore;
using TiendaOnline.Business.Articulos;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Repositories;

public class ArticuloRepository(TiendaDbContext context) : IArticuloRepository
{
    public async Task<IReadOnlyList<Articulo>> ListarActivosAsync(CancellationToken cancellationToken)
    {
        return await context.Articulos
            .AsNoTracking()
            .Include(a => a.ArticulosTiendas)
            .ThenInclude(at => at.Tienda)
            .Where(a => a.Activo)
            .OrderBy(a => a.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Articulo?> BuscarActivoAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Articulos
            .Include(a => a.ArticulosTiendas)
            .ThenInclude(at => at.Tienda)
            .FirstOrDefaultAsync(a => a.Id == id && a.Activo, cancellationToken);
    }

    public void Agregar(Articulo articulo)
    {
        context.Articulos.Add(articulo);
    }

    public async Task<bool> GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ErroresDeSqlServer.EsValorRepetido(ex))
        {
            return false;
        }
    }

    public async Task<bool> QuitarDeTiendaAsync(ArticuloTienda existencia, CancellationToken cancellationToken)
    {
        context.ArticulosTiendas.Remove(existencia);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ErroresDeSqlServer.EsReferenciaEnUso(ex))
        {
            return false;
        }
    }
}
