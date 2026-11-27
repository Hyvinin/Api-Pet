
using ApiPets.DTo;
using ApiPets.Models;
using ApiPets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPets.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetController(PetService petService) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Pet>>> GetPets()
        {
            return Ok(await petService.GetPets());
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Pet>> GetPetById(Guid id)
        {
            var pet = await petService.GetPetById(id);

            return pet is not null ? Ok(pet) : NotFound();
        }

        [HttpPost]
        [Authorize(Roles = "Adm")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Pet>> PostPet(
            [FromForm] PetCadastroDto dados)
        {
            var petInserido = await petService.PostPet(dados);

            return CreatedAtAction(
                nameof(GetPetById),
                new { id = petInserido.Id },
                petInserido
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Adm")]
        public async Task<ActionResult> PutPet(Guid id, Pet pet)
        {
            var petAtualizado = await petService.PutPet(id, pet);

            return petAtualizado is null ? NotFound() : NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Adm")]
        public async Task<ActionResult> DeletePet(Guid id)
        {
            var deletado = await petService.DeletePet(id);

            return deletado is null ? NotFound() : NoContent();
        }
    }
}
