using ApiPets.Models;
using ApiPets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPets.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Por padrão as solicitações requerem token
    public class PessoaController(PessoaService pessoaService) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pessoa>>> GetPessoa()
        {
            return Ok(await pessoaService.GetPessoa());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pessoa>> GetPessoaById(Guid id)
        {
            var pessoa = await pessoaService.GetPessoaById(id);
            return pessoa is not null ? Ok(pessoa) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<Pessoa>> PostPessoa(Pessoa pessoa)
        {
            var pessoaInserido = await pessoaService.PostPessoa(pessoa);
            return CreatedAtAction(nameof(GetPessoaById),new { id = pessoaInserido.Id },pessoaInserido
);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutPessoa(Guid id, Pessoa pessoa)
        {
            var pessoaAtualizado = await pessoaService.PutPessoa(id, pessoa);
            return pessoaAtualizado is null ? NotFound() : NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePessoa(Guid id)
        {
            var deletado = await pessoaService.DeletePessoa(id);
            return deletado is null ? NotFound() : NoContent();
        }
    }
}
