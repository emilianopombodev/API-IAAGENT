namespace API_Afiliaciones.Data.Core
{
    using API_Afiliaciones.Data.Entities;
    using Microsoft.EntityFrameworkCore;

    public class PMP_AfiliadosDB : DbContext
    {
        public PMP_AfiliadosDB(DbContextOptions<PMP_AfiliadosDB> options) : base(options)
        {
        }

        public DbSet<Afiliado> Afiliados => Set<Afiliado>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Afiliado>(entity =>
            {
                entity.ToTable("afiliados", "dbo");

                entity.HasKey(e => new { e.Contrato, e.Integrante });

                entity.Property(e => e.Apellido).HasMaxLength(60);
                entity.Property(e => e.Nombre).HasMaxLength(60);

                entity.Property(e => e.Documento)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.FechaNacimiento).HasColumnType("date");

                entity.Property(e => e.PlanCodigo)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Estado)
                    .HasMaxLength(15)
                    .IsUnicode(false);
            });
        }
    }
}
