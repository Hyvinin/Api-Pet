
using ApiPets.Data;
using ApiPets.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPets.Repositories
{
    public class PessoaRepository(AppDbContext context)
    {
        public async Task<IEnumerable<Pessoa>> GetPessoa()
        {
            return await context.Pessoas
                .Include(p => p.Pets)
                .Include(p => p.Adocoes)
                .ToListAsync();
        }

        public async Task<Pessoa?> GetPessoaById(Guid id)
        {
            return await context.Pessoas
                .Include(p => p.Pets)
                .Include(p => p.Adocoes)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> EmailExistente(string email, Guid? ignorarId = null)
        {
            return await context.Pessoas.AnyAsync(p =>
                p.Email == email &&
                (!ignorarId.HasValue || p.Id != ignorarId.Value));
        }

        public async Task<Guid> GetTipoUsuarioId()
        {
            var tipo = await context.Set<Tipo>()
                .FirstOrDefaultAsync(t => t.NomeTipo == "Usuário");

            if (tipo is null)
                throw new Exception("O tipo Usuário não foi encontrado.");

            return tipo.Id;
        }

        public async Task<Pessoa> Adicionar(Pessoa pessoa)
        {
            context.Pessoas.Add(pessoa);
            await context.SaveChangesAsync();

            return pessoa;
        }

        public async Task<Pessoa?> Atualizar(Pessoa pessoa)
        {
            var pessoaExistente = await context.Pessoas
                .FirstOrDefaultAsync(p => p.Id == pessoa.Id);

            if (pessoaExistente is null)
                return null;

            pessoaExistente.Nome = pessoa.Nome;
            pessoaExistente.Email = pessoa.Email;

            await context.SaveChangesAsync();

            return pessoaExistente;
        }

        public async Task<Pessoa?> Excluir(Guid id)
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
