using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Toons.Domain.Entidades;

namespace Toons.Infrastructure.Persistencia.Configuraciones;

public class RolConfiguracion : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> rol)
    {
        rol.ToTable("roles");
        rol.HasKey(r => r.Id);
        rol.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
        rol.Property(r => r.Descripcion).HasMaxLength(255);
        rol.Property(r => r.PuedePublicar).HasDefaultValue(false);
        rol.Property(r => r.PuedeModerar).HasDefaultValue(false);
        rol.Property(r => r.PuedeAdministrar).HasDefaultValue(false);
        rol.HasIndex(r => r.Nombre).IsUnique();
    }
}
