using ApiPets.Models;
using ApiPets.Repositories;

namespace ApiPets.Services
{
    public class PessoaService(PessoaRepository repository)
    {

        public async Task<IEnumerable<Pessoa>> GetPessoa()
        {
            return await repository.GetPessoa();
        }

        public async Task<Pessoa> GetPessoaById(Guid id)
        {
            return await repository.GetPessoaById(id);
        }

        public async Task<Pessoa> PostPessoa(Pessoa pessoa)
        {
            var emailExiste = await repository.EmailExistente(pessoa.Email);
            if (emailExiste)
            {
                throw new Exception("Este e-mail já está cadastrado");
            }

            return await repository.Adicionar(pessoa);
        }

        public async Task<Pessoa> PutPessoa(Guid id, Pessoa pessoa)
        {
            var pessoaExiste = await repository.GetPessoaById(id);

            if (pessoaExiste is null) return null;

            pessoa.Id = id;

            return await repository.Atualizar(pessoa);

        }

        public async Task<Pessoa> DeletePessoa(Guid id)
        {
            return await repository.Excluir(id);
        }
    }
}
