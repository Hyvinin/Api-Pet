using ApiPets.Data;
using ApiPets.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPets.Repositories
{
    public class PessoaRepository(AppDbContext context)
    {
        public async Task<IEnumerable<Pessoa>> GetPessoa()
        {
            return await context.Pessoas.Include(a => a.Pets).Include(a => a.Adocoes).ToListAsync();
        }

        public async Task<Pessoa> GetPessoaById(Guid id)
        {
            return await context.Pessoas.Include(a => a.Pets).Include(a => a.Adocoes).AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> EmailExistente(string email)
        {
            return await context.Pessoas.AnyAsync(a => a.Email == email);
        }

        public async Task<Pessoa> Adicionar(Pessoa pessoa)
        {
            context.Pessoas.Add(pessoa);
            await context.SaveChangesAsync();

            return pessoa;
        }

        public async Task<Pessoa> Atualizar(Pessoa pessoa)
        {
            context.Entry(pessoa).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return pessoa;
        }

        public async Task<Pessoa> Excluir(Guid id)
        {
            var pessoa = await context.Pessoas.FindAsync(id);

            if (pessoa is null)
                return null;

            context.Pessoas.Remove(pessoa);
            await context.SaveChangesAsync();

            return pessoa;
        }
    }
}