using ApiPets.DTo;
using ApiPets.Models;
using ApiPets.Repositories;

namespace ApiPets.Services
{
    public class PetService(
        PetRepository repository,
        IWebHostEnvironment environment)
    {
        public async Task<IEnumerable<Pet>> GetPets()
        {
            return await repository.GetPets();
        }

        public async Task<Pet?> GetPetById(Guid id)
        {
            return await repository.GetPetById(id);
        }

        public async Task<Pet> PostPet(PetCadastroDto dados)
        {
            var pet = new Pet
            {
                Id = Guid.NewGuid(),
                Nome = dados.Nome,
                Especie = dados.Especie,
                Raca = dados.Raca,
                Porte = dados.Porte,
                Sexo = dados.Sexo,
                Idade = dados.Idade,
                Vacina = dados.Vacina,
                Castrado = dados.Castrado,
                Localização = dados.Localização
            };

            if (dados.Foto != null && dados.Foto.Length > 0)
            {
                var pasta = Path.Combine(
                    environment.ContentRootPath,
                    "wwwroot",
                    "fotos"
                );

                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(dados.Foto.FileName);

                var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png" };

                if (!extensoesPermitidas.Contains(extensao.ToLowerInvariant()))
                    throw new Exception("Formato de imagem inválido.");

                var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
                var caminho = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    await dados.Foto.CopyToAsync(stream);
                }

                pet.Fotos = new List<FotoPet>
                {
                    new FotoPet
                    {
                        Id = Guid.NewGuid(),
                        Url = $"/fotos/{nomeArquivo}",
                        PetId = pet.Id
                    }
                };
            }

            return await repository.Adicionar(pet);
        }

        public async Task<Pet?> PutPet(Guid id, Pet pet)
        {
            var petExiste = await repository.GetPetById(id);

            if (petExiste is null)
                return null;

            pet.Id = id;

            return await repository.Atualizar(pet);
        }

        public async Task<Pet?> DeletePet(Guid id)
        {
            return await repository.Excluir(id);
        }
    }
}
