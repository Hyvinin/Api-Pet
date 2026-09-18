using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Adocao
    {
        public Guid Id { get; set; }
     
        public DateTime DataAdocao { get; set; } = DateTime.UtcNow;


        // Relação
        public Guid PetId { get; set; }

        public Pet? Pet { get; set; }


        public Guid PessoaId { get; set; }
        public Pessoa? Pessoa { get; set; }
    }
}
