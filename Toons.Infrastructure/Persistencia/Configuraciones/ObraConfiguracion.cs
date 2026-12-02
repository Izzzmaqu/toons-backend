using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Toons.Domain.Entidades;

namespace Toons.Infrastructure.Persistencia.Configuraciones;

public class ObraConfiguracion : IEntityTypeConfiguration<Obra>
{
    public void Configure(EntityTypeBuilder<Obra> obra)
    {
        obra.ToTable("obras", tabla =>
        {
            tabla.HasCheckConstraint("ck_obras_tipo", ValorEntre("tipo", TiposDeObra.Todos));
            tabla.HasCheckConstraint("ck_obras_estado", ValorEntre("estado", EstadosDeObra.Todos));
            tabla.HasCheckConstraint("ck_obras_clasificacion_edad", ValorEntre("clasificacion_edad", ClasificacionesDeEdad.Todas));
        });
        obra.HasKey(o => o.Id);
        obra.Property(o => o.Tipo).HasMaxLength(20).HasDefaultValue(TiposDeObra.Webtoon);
        obra.Property(o => o.Estado).HasMaxLength(20).HasDefaultValue(EstadosDeObra.EnEmision);
        obra.Property(o => o.ClasificacionEdad).HasMaxLength(20).HasDefaultValue(ClasificacionesDeEdad.TodoPublico);
        obra.Property(o => o.FechaActualizacion).HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAddOrUpdate();
        obra.Property(o => o.Titulo).HasMaxLength(200).IsRequired();
        obra.Property(o => o.Descripcion).HasMaxLength(1000).IsRequired();
        obra.Property(o => o.Portada).HasMaxLength(100).IsRequired();
        obra.HasOne(o => o.Creador)
            .WithMany(u => u.ObrasCreadas)
            .HasForeignKey(o => o.CreadorId)
            .OnDelete(DeleteBehavior.Restrict);
        obra.HasOne(o => o.Idioma)
            .WithMany(i => i.Obras)
            .HasForeignKey(o => o.IdiomaId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static string ValorEntre(string columna, IEnumerable<string> permitidos)
    {
        var lista = string.Join(", ", permitidos.Select(valor => $"'{valor}'"));
        return $"{columna} IN ({lista})";
    }
}
