public class Playlist
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public string? Descricao { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public List<Musica> Musicas { get; set; } = new List<Musica>();
}
