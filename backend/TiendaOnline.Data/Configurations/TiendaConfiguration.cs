using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Configurations;

public class TiendaConfiguration : IEntityTypeConfiguration<Tienda>
{
    public void Configure(EntityTypeBuilder<Tienda> builder)
    {
        builder.ToTable("Tiendas");

        builder.Property(t => t.Sucursal).HasMaxLength(100);
        builder.Property(t => t.Direccion).HasMaxLength(300);
    }
}
