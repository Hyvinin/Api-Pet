using ApiPets.Models;
using ApiPets.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPets.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class PetController(PetService petService) : ControllerBase
        {
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Pet>>> GetPets()
            {
                return Ok(await petService.GetPets());
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<Pet>> GetPetById(Guid id)
            {
                var pet = await petService.GetPetById(id);
                return pet is not null ? Ok(pet) : NotFound();
            }

            [HttpPost]
            public async Task<ActionResult<Pet>> PostPet(Pet pet)
            {
                var petInserido = await petService.PostPet(pet);
                return CreatedAtAction("GetPetById", new { id = pet.Id }, petInserido);
            }

            [HttpPut("{id}")]
            public async Task<ActionResult> PutPet(Guid id, Pet pet)
            {
                var petAtualizado = await petService.PutPet(id, pet);
                return petAtualizado is null ? NotFound() : NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<ActionResult> DeletePet(Guid id)
            {
                var deletado = await petService.DeletePet(id);
                return deletado is null ? NotFound() : NoContent();
            }

        }
}
