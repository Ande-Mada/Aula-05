public interface IPlaylistService
{
    IEnumerable<Playlist> GetAll();
    Playlist? GetById(int id);
    Playlist Create(CriarPlaylistDTO dto);
    bool Update(int id, CriarPlaylistDTO dto);
    bool Delete(int id);

    bool AddMusica(int playlistId, int musicaId);
    bool RemoveMusica(int playlistId, int musicaId);
    bool Reordenar(int playlistId, ReordenarMusicaDTO dto);
}