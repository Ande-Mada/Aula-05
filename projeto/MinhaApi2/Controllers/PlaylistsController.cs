using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PlaylistsController : ControllerBase
{
    private readonly IPlaylistService _service;

    public PlaylistsController(IPlaylistService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var playlist = _service.GetById(id);
        if (playlist == null) return NotFound();

        return Ok(playlist);
    }

    [HttpPost]
    public IActionResult Create(CriarPlaylistDTO dto)
    {
        try
        {
            var playlist = _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = playlist.Id }, playlist);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, CriarPlaylistDTO dto)
    {
        if (!_service.Update(id, dto))
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/musicas/{musicaId}")]
    public IActionResult AddMusica(int id, int musicaId)
    {
        if (!_service.AddMusica(id, musicaId))
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}/musicas/{musicaId}")]
    public IActionResult RemoveMusica(int id, int musicaId)
    {
        if (!_service.RemoveMusica(id, musicaId))
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/reordenar")]
    public IActionResult Reordenar(int id, ReordenarMusicaDTO dto)
    {
        if (!_service.Reordenar(id, dto))
            return NotFound();

        return NoContent();
    }
}
