
using ApiPets.Models;
using ApiPets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApiPets.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdocaoController(AdocaoService adocaoService) : ControllerBase
    {
        private bool EhAdministrador()
        {
            return User.IsInRole("Adm");
        }

        private Guid? ObterIdUsuario()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(id, out var usuarioId)
                ? usuarioId
                : null;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Adocao>>> GetAdocao()
        {
            if (EhAdministrador())
            {
                return Ok(await adocaoService.GetAdocao());
            }

            var pessoaId = ObterIdUsuario();

            if (pessoaId is null)
                return Unauthorized();

            return Ok(await adocaoService.GetAdocao(pessoaId));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Adocao>> GetAdocaoById(Guid id)
        {
            var adocao = await adocaoService.GetAdocaoById(id);

            if (adocao is null)
                return NotFound();

            if (!EhAdministrador() && adocao.PessoaId != ObterIdUsuario())
                return Forbid();

            return Ok(adocao);
        }

        [HttpPost]
        public async Task<ActionResult<Adocao>> PostAdocao(
            [FromBody] Adocao adocao)
        {
            var pessoaId = ObterIdUsuario();

            if (pessoaId is null)
                return Unauthorized();

            var adocaoInserida = await adocaoService.PostAdocao(
                adocao,
                pessoaId.Value
            );

            if (adocaoInserida is null)
            {
                return BadRequest(
                    "Não foi possível registrar a adoção. Verifique se o pet existe e se ainda está disponível."
                );
            }

            return CreatedAtAction(
                nameof(GetAdocaoById),
                new { id = adocaoInserida.Id },
                adocaoInserida
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutAdocao(
            Guid id,
            [FromBody] Adocao adocao)
        {
            var adocaoExistente = await adocaoService.GetAdocaoById(id);

            if (adocaoExistente is null)
                return NotFound();

            if (!EhAdministrador() && adocaoExistente.PessoaId != ObterIdUsuario())
                return Forbid();

            var adocaoAtualizada = await adocaoService.PutAdocao(id, adocao);

            return adocaoAtualizada is null ? NotFound() : NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAdocao(Guid id)
        {
            var adocaoExistente = await adocaoService.GetAdocaoById(id);

            if (adocaoExistente is null)
                return NotFound();

            if (!EhAdministrador() && adocaoExistente.PessoaId != ObterIdUsuario())
                return Forbid();

            var deletada = await adocaoService.DeleteAdocao(id);

            return deletada is null ? NotFound() : NoContent();
        }
    }
}
