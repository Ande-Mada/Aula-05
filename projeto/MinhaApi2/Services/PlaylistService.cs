public class PlaylistService : IPlaylistService
{
    private readonly IMusicaService _musicaService;

    public PlaylistService(IMusicaService musicaService)
    {
        _musicaService = musicaService;
    }

    public IEnumerable<Playlist> GetAll() => DataStore.Playlists;

    public Playlist? GetById(int id)
    {
        return DataStore.Playlists.FirstOrDefault(p => p.Id == id);
    }

    public Playlist Create(CriarPlaylistDTO dto)
    {
        if (dto.Nome is null)
            throw new ArgumentException("Nome da playlist é obrigatório", nameof(dto));

        if (DataStore.Playlists.Any(p => p.Nome == dto.Nome))
            throw new Exception("Nome de playlist já existe");

        var playlist = new Playlist
        {
            Id = DataStore.Playlists.Count + 1,
            Nome = dto.Nome,
            Descricao = dto.Descricao
        };

        DataStore.Playlists.Add(playlist);
        return playlist;
    }

    public bool Update(int id, CriarPlaylistDTO dto)
    {
        var playlist = GetById(id);
        if (playlist == null) return false;

        if (dto.Nome is not null)
            playlist.Nome = dto.Nome;

        playlist.Descricao = dto.Descricao;
        return true;
    }

    public bool Delete(int id)
    {
        var playlist = GetById(id);
        if (playlist == null) return false;

        DataStore.Playlists.Remove(playlist);
        return true;
    }

    public bool AddMusica(int playlistId, int musicaId)
    {
        var playlist = GetById(playlistId);
        var musica = _musicaService.GetById(musicaId);

        if (playlist == null || musica == null) return false;

        if (playlist.Musicas.Any(m => m.Id == musicaId)) return false;

        playlist.Musicas.Add(musica);
        return true;
    }

    public bool RemoveMusica(int playlistId, int musicaId)
    {
        var playlist = GetById(playlistId);
        if (playlist == null) return false;

        var musica = playlist.Musicas.FirstOrDefault(m => m.Id == musicaId);
        if (musica == null) return false;

        playlist.Musicas.Remove(musica);
        return true;
    }

    public bool Reordenar(int playlistId, ReordenarMusicaDTO dto)
    {
        var playlist = GetById(playlistId);
        if (playlist == null) return false;

        var musica = playlist.Musicas.FirstOrDefault(m => m.Id == dto.MusicaId);
        if (musica == null) return false;

        playlist.Musicas.Remove(musica);

        var novaPosicao = dto.NovaPosicao;
        if (novaPosicao < 0) novaPosicao = 0;
        if (novaPosicao > playlist.Musicas.Count)
            novaPosicao = playlist.Musicas.Count;

        playlist.Musicas.Insert(novaPosicao, musica);
        return true;
    }
}
