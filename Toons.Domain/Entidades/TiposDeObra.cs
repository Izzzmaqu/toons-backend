namespace Toons.Domain.Entidades;

public static class TiposDeObra
{
    public const string Manga = "manga";
    public const string Manhwa = "manhwa";
    public const string Manhua = "manhua";
    public const string Webtoon = "webtoon";
    public const string Comic = "comic";

    public static readonly IReadOnlyList<string> Todos = [Manga, Manhwa, Manhua, Webtoon, Comic];
}
