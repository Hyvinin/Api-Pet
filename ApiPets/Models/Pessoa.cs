using ApiPets.Validations;
using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Pessoa
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome completo é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(8, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        public string Senha { get; set; }
      
        //Relação
        public Guid TipoId { get; set; }
        public Tipo? Tipo { get; set; }

        //Relação com o pet
        public ICollection<Pet>? Pets { get; set; } = new List<Pet>();
        public ICollection<Adocao>? Adocoes { get; set; } = new List<Adocao>();
    }
}
