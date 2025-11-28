using Microsoft.EntityFrameworkCore;
using Tarea_de_2_tablas.Model;

namespace Tarea_de_2_tablas.DATA
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Genero> Generos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("usuario");
            modelBuilder.Entity<Genero>().ToTable("genero");

            modelBuilder.Entity<Genero>()
                .HasOne(g => g.Usuario)
                .WithOne(u => u.GeneroRel)
                .HasForeignKey<Genero>(g => g.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}