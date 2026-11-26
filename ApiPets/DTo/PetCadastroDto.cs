namespace ApiPets.DTo
{
    public class PetCadastroDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public string Porte { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Vacina { get; set; } = string.Empty;
        public string Castrado { get; set; } = string.Empty;
        public string Localização { get; set; } = string.Empty;

        public IFormFile? Foto { get; set; }
    }
}
