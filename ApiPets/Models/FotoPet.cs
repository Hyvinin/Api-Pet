using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiPets.Models
{
    public class FotoPet
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Url { get; set; } = string.Empty;

        public Guid PetId { get; set; }

        [JsonIgnore]
        public Pet Pet { get; set; } = null!;

    }
}
