namespace Toons.Domain.Entidades;

public class Idioma
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Codigo { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Obra> Obras { get; set; } = [];
}
