using ApiPets.Models;
using ApiPets.Repositories;

namespace ApiPets.Services
{
    public class AdocaoService(AdocaoRepository repository)
    {
        public async Task<IEnumerable<Adocao>> GetAdocao()
        {
            return await repository.GetAdocao();
        }

        public async Task<Adocao> GetAdocaoById(Guid id)
        {
            return await repository.GetAdocaoById(id);
        }

        public async Task<Adocao> PostAdocao(Adocao adocao)
        {
            var petJaFoiAdotado = await repository.PetJaFoiAdotado(adocao.PetId);

            if (petJaFoiAdotado)
                return null;

            return await repository.Adicionar(adocao);
        }

        public async Task<Adocao> PutAdocao(Guid id, Adocao adocao)
        {
            var adocaoExiste = await repository.GetAdocaoById(id);

            if (adocaoExiste is null)
                return null;

            adocao.Id = id;

            return await repository.Atualizar(adocao);
        }

        public async Task<Adocao> DeleteAdocao(Guid id)
        {
            return await repository.Excluir(id);
        }
    }
}
