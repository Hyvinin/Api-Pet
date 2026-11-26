using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Senha { get; set; }
    }
}
