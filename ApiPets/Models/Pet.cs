using System.ComponentModel.DataAnnotations;

namespace ApiPets.Models
{
    public class Pet
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A espécie do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Especie { get; set; }
        
        [Required(ErrorMessage = "A raça do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Raca { get; set; }

        [Required(ErrorMessage = "O porte do pet é obrigatório (porte pequeno ou grande).")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Porte { get; set; }

        [Required(ErrorMessage = "O sexo do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 10 caracteres")]
        public string Sexo { get; set; }

        [Range(1, 30, ErrorMessage = "A idade é obrigatória.")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "As vacinas do pet é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Vacina { get; set; }

        [Required(ErrorMessage = "Se o pet é castrado ou não é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 20 caracteres")]
        public string Castrado { get; set; }

        [Required(ErrorMessage = "A localização do pet é obrigatório.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 50 caracteres")]
        public string Localização { get; set; }

        [Required(ErrorMessage = "A descrição do pet é obrigatório.")]
        [StringLength(600, MinimumLength = 3, ErrorMessage = "Esse campo deve ter entre 3 e 100 caracteres")]
        public string Descrição { get; set; }

        public ICollection<FotoPet> Fotos { get; set; } = new List<FotoPet>();
        public Pessoa? Pessoa { get; set; }
        
    }
}
