using ApiPets.Models;
using ApiPets.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPets.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdocaoController(AdocaoService adocaoService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Adocao>>> GetAdocao()
        {
            return Ok(await adocaoService.GetAdocao());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Adocao>> GetAdocaoById(Guid id)
        {
            var adocao = await adocaoService.GetAdocaoById(id);
            return adocao is not null ? Ok(adocao) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<Adocao>> PostAdocao(Adocao adocao)
        {
            var adocaoInserido = await adocaoService.PostAdocao(adocao);

            if (adocaoInserido is null)
                return BadRequest("Esse pet já foi adotado ou não existe.");

            return CreatedAtAction(
                nameof(GetAdocaoById),
                new { id = adocaoInserido.Id },
                adocaoInserido
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutAdocao(Guid id, Adocao adocao)
        {
            var adocaoAtualizado = await adocaoService.PutAdocao(id, adocao);
            return adocaoAtualizado is null ? NotFound() : NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAdocao(Guid id)
        {
            var deletado = await adocaoService.DeleteAdocao(id);
            return deletado is null ? NotFound() : NoContent();
        }
    }
}
