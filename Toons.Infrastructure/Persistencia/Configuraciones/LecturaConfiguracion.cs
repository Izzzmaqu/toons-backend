using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Toons.Domain.Entidades;

namespace Toons.Infrastructure.Persistencia.Configuraciones;

public class LecturaConfiguracion : IEntityTypeConfiguration<Lectura>
{
    public void Configure(EntityTypeBuilder<Lectura> lectura)
    {
        lectura.ToTable(
            "lecturas",
            tabla => tabla.HasCheckConstraint("ck_lecturas_ultima_pagina", "ultima_pagina >= 1"));
        lectura.HasKey(l => l.Id);
        lectura.Property(l => l.UltimaPagina).HasDefaultValue(1).HasSentinel(1);
        lectura.Property(l => l.Completado).HasDefaultValue(false);
        lectura.HasIndex(l => l.FechaLectura);
        lectura.HasOne(l => l.Usuario)
            .WithMany(u => u.Lecturas)
            .HasForeignKey(l => l.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        lectura.HasOne(l => l.Capitulo)
            .WithMany(c => c.Lecturas)
            .HasForeignKey(l => l.CapituloId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
