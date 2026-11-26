using ApiPets.Validations;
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

        [Range(18, 110, ErrorMessage = "A idade é obrigatória.")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "O CEP deve ter 8 caracteres")]
        public string CEP { get; set; }

        [Required(ErrorMessage = "O rua é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O endereço deve ter entre 5 e 100 caracteres")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "O bairro é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O endereço deve ter entre 5 e 100 caracteres")]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "O número da residência é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O endereço deve ter entre 5 e 100 caracteres")]
        public string NumeroDaCasa { get; set; }

        [Required(ErrorMessage = "O Estado é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O endereço deve ter entre 5 e 100 caracteres")]
        public string Estado { get; set; }


        [Required(ErrorMessage = "O número de telefone é obrigatório.")]
        [StringLength(13, MinimumLength = 11, ErrorMessage = "O endereço deve ter entre 11 e 13 caracteres")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "O CPF deve conter 11 números.")]
        [CpfValidation(ErrorMessage = "O CPF informado é inválido.")]
        public string CPF { get; set; }
    }
}
