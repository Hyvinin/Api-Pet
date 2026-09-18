using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiPets.Models
{
    public class Pessoa
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
        public string Email { get; set; }

        [Range(18, 110, ErrorMessage = "A idade é obrigatória.")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O endereço deve ter entre 5 e 100 caracteres")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "O número de telefone é obrigatório.")]
        [StringLength(13, MinimumLength = 11, ErrorMessage = "O endereço deve ter entre 11 e 13 caracteres")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        public string Senha { get; set; }
      
        //Relação
        public Guid TipoId { get; set; }
        public Tipo? Tipo { get; set; }

        //Relação com o pet
        public ICollection<Pet>? Pets { get; set; } = new List<Pet>();
        public ICollection<Adocao>? Adocoes { get; set; } = new List<Adocao>();
    }
}
