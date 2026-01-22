using Disquera.Models;
using Microsoft.EntityFrameworkCore;

namespace Disquera.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Persona> Personas => Set<Persona>();
        public DbSet<Autor> Autores => Set<Autor>();
        public DbSet<Disco> Discos => Set<Disco>();
        public DbSet<Cancion> Canciones => Set<Cancion>();
        public DbSet<DiscoAutor> DiscoAutores => Set<DiscoAutor>();
        public DbSet<DiscoCancion> DiscoCanciones => Set<DiscoCancion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Persona 
            modelBuilder.Entity<Persona>(entity =>
            {
                entity.ToTable("Personas");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired();
                entity.Property(e => e.ap1).IsRequired();
                entity.Property(e => e.ap2).IsRequired();
                entity.Property(e => e.telefono).IsRequired();
            });
            //Autor
            modelBuilder.Entity<Autor>(Entity =>
            {
                Entity.ToTable("Autores");
                Entity.HasKey(e => e.idAutor);
                Entity.Property(e => e.nombre).IsRequired();
            });
            //Disco
            modelBuilder.Entity<Disco>(entity =>
            {
                entity.ToTable("Discos");
                entity.HasKey(e => e.idDisco);
                entity.Property(e => e.titulo).IsRequired();
                entity.Property(e => e.anyo).IsRequired();
            });
            //Cancion
            modelBuilder.Entity<Cancion>(entity =>
            {
                entity.ToTable("Canciones");
                entity.HasKey(e => e.idCancion);
                entity.Property(e => e.titulo).IsRequired();
                entity.Property(e => e.duracion).IsRequired();
            });
            //DiscoAutor
            modelBuilder.Entity<DiscoAutor>(entity =>
            {
                entity.ToTable("DiscoAutores");
                entity.HasKey(e => new { e.idDisco, e.idAutor });
                entity.HasOne(e => e.Disco)
                      .WithMany(d => d.discosAutores)
                      .HasForeignKey(e => e.idDisco);
                entity.HasOne(e => e.Autor)
                      .WithMany(a => a.discosAutores)
                      .HasForeignKey(e => e.idAutor);
            });
            //DiscoCancion
            modelBuilder.Entity<DiscoCancion>(entity =>
            {
                entity.ToTable("DiscoCanciones");
                entity.HasKey(e => new { e.idDisco, e.idCancion });
                entity.HasOne(e => e.Disco)
                      .WithMany(d => d.discosCanciones)
                      .HasForeignKey(e => e.idDisco);
                entity.HasOne(e => e.Cancion)
                      .WithMany(c => c.discosCanciones)
                      .HasForeignKey(e => e.idCancion);
            });
        }
    }
}
