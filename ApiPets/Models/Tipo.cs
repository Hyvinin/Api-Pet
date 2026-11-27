using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiPets.Models
{
    [Table("Tipos")]
    public class Tipo
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O tipo de usuário é obrigatório.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Esse campo deve ter entre 3 e 100 caracteres.")]
        public string NomeTipo { get; set; } = string.Empty;
    }
}