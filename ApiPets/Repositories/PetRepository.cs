
using ApiPets.Data;
using ApiPets.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPets.Repositories
{
    public class PetRepository(AppDbContext context)
    {
        private readonly AppDbContext _context = context;

        public async Task<IEnumerable<Pet>> GetPets()
        {
            return await _context.Pets.Include(p => p.Fotos) .ToListAsync();
        }

        public async Task<Pet?> GetPetById(Guid id)
        {
            return await _context.Pets.Include(p => p.Fotos).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pet> Adicionar(Pet pet)
        {
            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
            return pet;
        }

        public async Task<Pet> Atualizar(Pet pet)
        {
            _context.Entry(pet).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return pet;
        }

        public async Task<Pet?> Excluir(Guid id)
        {
            var pet = await _context.Pets.FindAsync(id);

            if (pet is null)
                return null;

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return pet;
        }
    }
}
