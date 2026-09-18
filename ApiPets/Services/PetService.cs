using ApiPets.Models;
using ApiPets.Repositories;

namespace ApiPets.Services
{
    public class PetService(PetRepository repository)
    {

        public async Task<IEnumerable<Pet>> GetPets()
        {
            return await repository.GetPets();
        }
        public async Task<Pet> GetPetById(Guid id)
        {
            return await repository.GetPetById(id);
        }

        public async Task<Pet> PostPet(Pet pet)
        {
            return await repository.Adicionar(pet);
        }
        public async Task<Pet> PutPet(Guid id, Pet pet)
        {
            var petExiste = await repository.GetPetById(id);

            if (petExiste is null) return null;
                    
            pet.Id = id;

            return await repository.Atualizar(pet);

        }

        public async Task<Pet> DeletePet(Guid id)
        {
            return await repository.Excluir(id);
        }
    }
}
