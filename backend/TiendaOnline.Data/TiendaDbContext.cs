using Microsoft.EntityFrameworkCore;
using TiendaOnline.Entities;

namespace TiendaOnline.Data;

public class TiendaDbContext(DbContextOptions<TiendaDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Tienda> Tiendas { get; set; }
    public DbSet<Articulo> Articulos { get; set; }
    public DbSet<ArticuloTienda> ArticulosTiendas { get; set; }
    public DbSet<Compra> Compras { get; set; }
    public DbSet<CompraDetalle> ComprasDetalle { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<FechaUtcConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TiendaDbContext).Assembly);
    }
}
