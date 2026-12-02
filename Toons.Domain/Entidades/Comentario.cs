namespace Toons.Domain.Entidades;

public class Comentario
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public int ObraId { get; set; }
    public Obra Obra { get; set; } = null!;
    public int? ComentarioPadreId { get; set; }
    public Comentario? ComentarioPadre { get; set; }
    public ICollection<Comentario> Respuestas { get; set; } = [];
    public required string Texto { get; set; }
    public bool Visible { get; set; } = true;
    public DateTime Fecha { get; set; }
}
