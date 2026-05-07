public class MusicaService : IMusicaService
{
    public IEnumerable<Musica> GetAll() => DataStore.Catalogo;

    public Musica? GetById(int id)
    {
        return DataStore.Catalogo.FirstOrDefault(m => m.Id == id);
    }
}