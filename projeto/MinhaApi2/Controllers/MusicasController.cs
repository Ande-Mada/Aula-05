using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MusicasController : ControllerBase
{
    private readonly IMusicaService _service;

    public MusicasController(IMusicaService service)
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
        var musica = _service.GetById(id);
        if (musica == null) return NotFound();
        return Ok(musica);
    }
}