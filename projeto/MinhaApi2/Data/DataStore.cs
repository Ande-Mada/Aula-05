public static class DataStore
{
    public static IReadOnlyList<Musica> Catalogo { get; } = new List<Musica>
    {
        new Musica { Id = 1, Nome = "Musica 1", Artista = "Artista A", Genero = "Pop", Duracao = TimeSpan.FromMinutes(3) },
        new Musica { Id = 2, Nome = "Musica 2", Artista = "Artista B", Genero = "Rock", Duracao = TimeSpan.FromMinutes(4) }
    };

    public static List<Playlist> Playlists { get; } = new List<Playlist>();
}