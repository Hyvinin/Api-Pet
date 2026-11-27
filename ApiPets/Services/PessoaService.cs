
using ApiPets.Models;
using ApiPets.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ApiPets.Services
{
    public class PessoaService(
        PessoaRepository repository,
        IPasswordHasher<Pessoa> passwordHasher)
    {
        public async Task<IEnumerable<Pessoa>> GetPessoa()
        {
            return await repository.GetPessoa();
        }

        public async Task<Pessoa?> GetPessoaById(Guid id)
        {
            return await repository.GetPessoaById(id);
        }

        public async Task<Pessoa> PostPessoa(Pessoa pessoa)
        {
            var emailExiste = await repository.EmailExistente(pessoa.Email);

            if (emailExiste)
                throw new Exception("Este e-mail já está cadastrado.");

            pessoa.Id = Guid.NewGuid();

            // Todo cadastro público recebe o tipo Usuário.
            pessoa.TipoId = await repository.GetTipoUsuarioId();

            pessoa.Senha = passwordHasher.HashPassword(
                pessoa,
                pessoa.Senha
            );

            return await repository.Adicionar(pessoa);
        }

        public async Task<Pessoa?> PutPessoa(Guid id, Pessoa pessoa)
        {
            var pessoaExiste = await repository.GetPessoaById(id);

            if (pessoaExiste is null)
                return null;

            var emailExiste = await repository.EmailExistente(pessoa.Email, id);

            if (emailExiste)
                throw new InvalidOperationException(
                    "Este e-mail já está cadastrado."
                );

            pessoa.Id = id;

            return await repository.Atualizar(pessoa);
        }

        public async Task<Pessoa?> DeletePessoa(Guid id)
        {
            return await repository.Excluir(id);
        }
    }
}
