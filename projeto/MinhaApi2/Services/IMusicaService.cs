public interface IMusicaService
{
    IEnumerable<Musica> GetAll();
    Musica? GetById(int id);
}