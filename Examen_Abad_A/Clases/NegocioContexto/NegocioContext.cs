using Microsoft.EntityFrameworkCore;

namespace NegocioApp
{
    public class NegocioContext : DbContext
    {
        public DbSet<Negocio> Negocios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-7AAG0E9\\MSSQLSERVER01;Database=Negocios;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Negocio>(entity =>
            {
                entity.Property(n => n.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(n => n.Direccion).IsRequired().HasMaxLength(200);
                entity.Property(n => n.TipoNegocio).IsRequired().HasMaxLength(50);
                entity.Property(n => n.Telefono).HasMaxLength(15);
                entity.Property(n => n.Email).HasMaxLength(100);
                entity.Property(n => n.Estado).HasMaxLength(20);

                entity.Property(n => n.IngresosMensuales)
                    .HasColumnType("decimal(18,2)");

                entity.Property(n => n.IngresosAnuales)
                    .HasColumnType("decimal(18,2)");
            });
        }
    }
}