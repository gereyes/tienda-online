using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Configurations;

public class CompraDetalleConfiguration : IEntityTypeConfiguration<CompraDetalle>
{
    public void Configure(EntityTypeBuilder<CompraDetalle> builder)
    {
        builder.ToTable("ComprasDetalle", t =>
        {
            t.HasCheckConstraint("CK_ComprasDetalle_Cantidad", "[Cantidad] > 0");
            t.HasCheckConstraint("CK_ComprasDetalle_PrecioUnitario", "[PrecioUnitario] > 0");
        });

        builder.Property(d => d.PrecioUnitario).HasPrecision(18, 2);

        // Un artículo de una tienda aparece una sola vez por compra; si se llevan más, sube Cantidad.
        builder.HasIndex(d => new { d.CompraId, d.ArticuloId, d.TiendaId }).IsUnique();

        builder.HasOne(d => d.Compra)
            .WithMany(c => c.Detalles)
            .HasForeignKey(d => d.CompraId)
            .OnDelete(DeleteBehavior.Restrict);

        // Apunta a la combinación artículo + tienda, no a cada uno por separado.
        builder.HasOne(d => d.ArticuloTienda)
            .WithMany()
            .HasForeignKey(d => new { d.ArticuloId, d.TiendaId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
