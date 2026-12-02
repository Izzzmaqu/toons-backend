namespace Toons.Application.Reportes;

public sealed record ReportePopularidadObrasDto(
    ResumenPopularidadObrasDto Resumen,
    IReadOnlyList<FilaPopularidadObraDto> Filas);

public sealed record ResumenPopularidadObrasDto(
    int TotalObras,
    int TotalLecturas,
    int TotalFavoritos);

public sealed record FilaPopularidadObraDto(
    int ObraId,
    string Titulo,
    int Capitulos,
    int Lecturas,
    int Favoritos,
    double? PromedioCalificacion,
    int Comentarios);
