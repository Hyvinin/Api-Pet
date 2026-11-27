
using ApiPets.Models;
using ApiPets.Repositories;

namespace ApiPets.Services
{
    public class AdocaoService(
        AdocaoRepository repository,
        PetRepository petRepository,
        PessoaRepository pessoaRepository)
    {
        public async Task<IEnumerable<Adocao>> GetAdocao(Guid? pessoaId = null)
        {
            var adocoes = await repository.GetAdocao();

            if (pessoaId.HasValue)
            {
                return adocoes.Where(a => a.PessoaId == pessoaId.Value);
            }

            return adocoes;
        }

        public async Task<Adocao?> GetAdocaoById(Guid id)
        {
            return await repository.GetAdocaoById(id);
        }

        public async Task<Adocao?> PostAdocao(Adocao adocao, Guid pessoaId)
        {
            var petExiste = await petRepository.GetPetById(adocao.PetId);

            if (petExiste is null)
                return null;

            var pessoaExiste = await pessoaRepository.GetPessoaById(pessoaId);

            if (pessoaExiste is null)
                return null;

            var petJaFoiAdotado = await repository.PetJaFoiAdotado(adocao.PetId);

            if (petJaFoiAdotado)
                return null;

            adocao.Id = Guid.NewGuid();
            adocao.PessoaId = pessoaId;
            adocao.DataAdocao = DateTime.UtcNow;

            return await repository.Adicionar(adocao);
        }

        public async Task<Adocao?> PutAdocao(Guid id, Adocao adocao)
        {
            var adocaoExiste = await repository.GetAdocaoById(id);

            if (adocaoExiste is null)
                return null;

            // Preserva os dados que não podem ser alterados.
            adocao.Id = adocaoExiste.Id;
            adocao.PessoaId = adocaoExiste.PessoaId;
            adocao.PetId = adocaoExiste.PetId;
            adocao.DataAdocao = adocaoExiste.DataAdocao;

            return await repository.Atualizar(adocao);
        }

        public async Task<Adocao?> DeleteAdocao(Guid id)
        {
            return await repository.Excluir(id);
        }
    }
}
