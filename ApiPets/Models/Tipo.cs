using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Tipo
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do pet é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string NomeTipo { get; set; }
    }
}
