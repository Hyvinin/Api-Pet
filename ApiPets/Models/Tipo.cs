using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Tipo
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "A pessoa tem que obrigatoriamente se identificar.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string NomeTipo { get; set; }
    }
}
