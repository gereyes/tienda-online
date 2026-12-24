using Microsoft.EntityFrameworkCore;
using TiendaOnline.Entities;

namespace TiendaOnline.Data;

public class TiendaDbContext(DbContextOptions<TiendaDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Tienda> Tiendas => Set<Tienda>();
    public DbSet<Articulo> Articulos => Set<Articulo>();
    public DbSet<ArticuloTienda> ArticulosTiendas => Set<ArticuloTienda>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<CompraDetalle> ComprasDetalle => Set<CompraDetalle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TiendaDbContext).Assembly);
}
