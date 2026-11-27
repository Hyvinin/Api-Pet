
using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Pessoa
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome completo é obrigatório.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "A senha deve ter entre 8 e 100 caracteres.")]
        public string Senha { get; set; } = string.Empty;

        public Guid TipoId { get; set; }

        public Tipo? Tipo { get; set; }

        public ICollection<Pet>? Pets { get; set; } = new List<Pet>();

        public ICollection<Adocao>? Adocoes { get; set; } = new List<Adocao>();
    }
}
