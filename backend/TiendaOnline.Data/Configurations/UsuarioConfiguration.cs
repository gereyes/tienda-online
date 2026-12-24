using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaOnline.Entities;

namespace TiendaOnline.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios", t =>
            t.HasCheckConstraint("CK_Usuarios_Rol", "[Rol] IN (N'Admin', N'Cliente')"));

        builder.Property(u => u.Email).HasMaxLength(256);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.PasswordHash).HasMaxLength(500);
        builder.Property(u => u.Rol).HasConversion<string>().HasMaxLength(20);
    }
}
