using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuarios");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                      .HasColumnName("id");

                entity.Property(x => x.UsuarioNombre)
                      .HasColumnName("usuario");

                entity.Property(x => x.Password)
                      .HasColumnName("password");
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("clientes");

                entity.HasKey(x => x.Clave);

                entity.Property(x => x.Clave)
                      .HasColumnName("clave");

                entity.Property(x => x.Nombre)
                      .HasColumnName("nombre");

                entity.Property(x => x.Edad)
                      .HasColumnName("edad");

                entity.Property(x => x.FechaNacimiento)
                      .HasColumnName("fecha_nacimiento");
            });

            base.OnModelCreating(modelBuilder);
        }

    }
}
