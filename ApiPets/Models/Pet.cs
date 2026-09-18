using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Pet
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do pet é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A espécie do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Especie { get; set; }
        
        [Required(ErrorMessage = "A raça do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Raca { get; set; }

        [Required(ErrorMessage = "O sexo do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Sexo { get; set; }

        [Required(ErrorMessage = "A idade é obrigatória.")]
        public int Idade { get; set; }

        public Pessoa? Pessoa { get; set; }
    }
}
