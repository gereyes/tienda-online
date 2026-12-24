using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Configurations;

public class ArticuloTiendaConfiguration : IEntityTypeConfiguration<ArticuloTienda>
{
    public void Configure(EntityTypeBuilder<ArticuloTienda> builder)
    {
        builder.ToTable("ArticulosTiendas", t =>
            t.HasCheckConstraint("CK_ArticulosTiendas_Stock", "[Stock] >= 0"));

        builder.HasKey(at => new { at.ArticuloId, at.TiendaId });
        builder.Property(at => at.Fecha).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(at => at.Articulo)
            .WithMany(a => a.ArticulosTiendas)
            .HasForeignKey(at => at.ArticuloId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(at => at.Tienda)
            .WithMany(t => t.ArticulosTiendas)
            .HasForeignKey(at => at.TiendaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
