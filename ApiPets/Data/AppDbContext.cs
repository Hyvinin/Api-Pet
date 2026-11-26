using ApiPets.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPets.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }

        public DbSet<Pet> Pets { get; set; }

        public DbSet<Adocao> Adocoes { get; set; }

        public DbSet<FotoPet> Fotos { get; set; }
    }
}