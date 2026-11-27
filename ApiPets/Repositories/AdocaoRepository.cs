
using ApiPets.Data;
using ApiPets.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPets.Repositories
{
    public class AdocaoRepository(AppDbContext context)
    {
        public async Task<IEnumerable<Adocao>> GetAdocao()
        {
            return await context.Adocoes
                .Include(a => a.Pet)
                .Include(a => a.Pessoa)
                .ToListAsync();
        }

        public async Task<Adocao?> GetAdocaoById(Guid id)
        {
            return await context.Adocoes
                .Include(a => a.Pet)
                .Include(a => a.Pessoa)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> PetJaFoiAdotado(Guid petId)
        {
            return await context.Adocoes
                .AnyAsync(a => a.PetId == petId);
        }

        public async Task<Adocao> Adicionar(Adocao adocao)
        {
            context.Adocoes.Add(adocao);
            await context.SaveChangesAsync();

            return adocao;
        }

        public async Task<Adocao> Atualizar(Adocao adocao)
        {
            context.Entry(adocao).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return adocao;
        }

        public async Task<Adocao?> Excluir(Guid id)
        {
            var adocao = await context.Adocoes.FindAsync(id);

            if (adocao is null)
                return null;

            context.Adocoes.Remove(adocao);
            await context.SaveChangesAsync();

            return adocao;
        }
    }
}
