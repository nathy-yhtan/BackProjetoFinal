using BackProjetoFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace BackProjetoFinal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
        public DbSet<Grupo> Grupos { get; set; }

        public DbSet<Ingredientes> Ingredientes { get; set; }

        public DbSet<Prato> Pratos { get; set; }

        public DbSet<Refeicao> Refeicoes { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<PostInstagram> PostsInstagram { get; set; }

        public DbSet<ClienteIngrediente> ClienteIngredientes { get; set; }
        public object PratoIngredientes { get; internal set; }
    }
}
