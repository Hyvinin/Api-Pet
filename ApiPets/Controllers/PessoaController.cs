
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
    public class PessoaController(PessoaService pessoaService) : ControllerBase
    {
        private bool EhAdministrador()
        {
            return User.IsInRole("Adm");
        }

        private bool EhDonoDaConta(Guid id)
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(idUsuario, out var usuarioId)
                && usuarioId == id;
        }

        private static object ParaResposta(Pessoa pessoa)
        {
            return new
            {
                pessoa.Id,
                pessoa.Nome,
                pessoa.Email,
                pessoa.TipoId,
                pessoa.Tipo,
                pessoa.Pets,
                pessoa.Adocoes
            };
        }

        [HttpGet]
        [Authorize(Roles = "Adm")]
        public async Task<ActionResult> GetPessoa()
        {
            var pessoas = await pessoaService.GetPessoa();

            return Ok(pessoas.Select(ParaResposta));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetPessoaById(Guid id)
        {
            if (!EhAdministrador() && !EhDonoDaConta(id))
                return Forbid();

            var pessoa = await pessoaService.GetPessoaById(id);

            if (pessoa is null)
                return NotFound();

            return Ok(ParaResposta(pessoa));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> PostPessoa(Pessoa pessoa)
        {
            try
            {
                var pessoaInserida = await pessoaService.PostPessoa(pessoa);

                return CreatedAtAction(
                    nameof(GetPessoaById),
                    new { id = pessoaInserida.Id },
                    ParaResposta(pessoaInserida)
                );
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutPessoa(Guid id, Pessoa pessoa)
        {
            if (!EhAdministrador() && !EhDonoDaConta(id))
                return Forbid();

            try
            {
                var pessoaAtualizada = await pessoaService.PutPessoa(id, pessoa);

                if (pessoaAtualizada is null)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePessoa(Guid id)
        {
            if (!EhAdministrador() && !EhDonoDaConta(id))
                return Forbid();

            var deletada = await pessoaService.DeletePessoa(id);

            if (deletada is null)
                return NotFound();

            return NoContent();
        }
    }
}
