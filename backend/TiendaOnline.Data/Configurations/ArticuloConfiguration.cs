using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Configurations;

public class ArticuloConfiguration : IEntityTypeConfiguration<Articulo>
{
    public void Configure(EntityTypeBuilder<Articulo> builder)
    {
        builder.ToTable("Articulos", t =>
            t.HasCheckConstraint("CK_Articulos_Precio", "[Precio] > 0"));

        builder.Property(a => a.Codigo).HasMaxLength(50);
        builder.HasIndex(a => a.Codigo).IsUnique();
        builder.Property(a => a.Nombre).HasMaxLength(150);
        builder.Property(a => a.Descripcion).HasMaxLength(1000);
        builder.Property(a => a.Precio).HasPrecision(18, 2);
        builder.Property(a => a.ImagenUrl).HasMaxLength(500);
    }
}
