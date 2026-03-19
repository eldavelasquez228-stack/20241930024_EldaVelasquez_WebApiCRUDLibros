using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Elemento> Elementos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Activo).HasDefaultValue(true);
            });

            modelBuilder.Entity<Elemento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Descripcion).HasMaxLength(1000).IsRequired();
                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.HasOne(e => e.Categoria)
                      .WithMany()
                      .HasForeignKey(e => e.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
