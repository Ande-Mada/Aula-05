using Microsoft.AspNetCore.Mvc;
using minhaApi.Models;
using minhaApi.Services;

namespace minhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutoService _Service;

        public ProdutosController(ProdutoService Service)
        {
            _Service = Service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_Service.ObterTodos());
        }

        [HttpPost]
        public IActionResult Post([FromBody] Produto produto)
        {
            var novo = _Service.Adicionar(produto);
            return Created("", novo);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Produto produto)
        {
            var atualizado = _Service.Atualizar(id, produto);
            if (atualizado == null)
                return NotFound();
            return Ok(atualizado);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var removido = _Service.Remover(id);
            if (!removido)
                return NotFound();
            return NoContent();
        }

    }
}