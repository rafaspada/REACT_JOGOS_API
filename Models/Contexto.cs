using Microsoft.EntityFrameworkCore;

namespace API_Projeto.Models
{
    public class Contexto: DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options)
        {
        }

        public DbSet<Jogo> Jogos { get; set; }
        public DbSet<Consoles> Consoles { get; set; }

    }
}
