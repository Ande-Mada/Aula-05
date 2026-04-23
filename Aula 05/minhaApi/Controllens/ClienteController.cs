using Microsoft.AspNetCore.Mvc;
using minhaApi.Models;
using minhaApi.Services;

namespace minhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClientesController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_clienteService.ObterTodos());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var cliente = _clienteService.ObterPorId(id);
            if (cliente == null)
                return NotFound();
            return Ok(cliente);
        }

[HttpPost]
public IActionResult Post([FromBody] Cliente cliente)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var novo = _clienteService.Adicionar(cliente);
    return CreatedAtAction(nameof(Get), new { id = novo.Id }, novo);
}

[HttpPut("{id}")]
public IActionResult Put(int id, [FromBody] Cliente cliente)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var atualizado = _clienteService.Atualizar(id, cliente);
    if (atualizado == null)
        return NotFound();

    return Ok(atualizado);
}
}
}