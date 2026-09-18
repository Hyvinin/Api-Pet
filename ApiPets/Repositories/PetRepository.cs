using ApiPets.Data;
using ApiPets.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPets.Repositories
{
    public class PetRepository(AppDbContext context)
    {
        public async Task<IEnumerable<Pet>> GetPets()
        {
            return await context.Pets.ToListAsync(); //está dando erro aqui//
        }

        public async Task<Pet> GetPetById(Guid id)
        {
            return await context.Pets.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Pet> Adicionar(Pet pet)
        {
            context.Pets.Add(pet);
            await context.SaveChangesAsync();
            return pet;
        }

        public async Task<Pet> Atualizar(Pet pet)
        {
            context.Entry(pet).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return pet;
        }

        public async Task<Pet> Excluir(Guid id)
        {
            var pet = await context.Pets.FindAsync(id);
            if (pet is null) return null;
            context.Pets.Remove(pet);
            await context.SaveChangesAsync();
            return pet;
        }
    }
}
