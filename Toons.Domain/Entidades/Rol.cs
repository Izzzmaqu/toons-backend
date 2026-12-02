namespace Toons.Domain.Entidades;

public class Rol
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? Descripcion { get; set; }
    public bool PuedePublicar { get; set; }
    public bool PuedeModerar { get; set; }
    public bool PuedeAdministrar { get; set; }
    public ICollection<Usuario> Usuarios { get; set; } = [];
}
