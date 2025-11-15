using Microsoft.EntityFrameworkCore;
using ControlAsistenciaAPI.Models;

namespace ControlAsistenciaAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<PeriodoAcademico> PeriodosAcademicos { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<QuejaReclamo> QuejasReclamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar Docente
            modelBuilder.Entity<Docente>(entity =>
            {
                entity.Property(d => d.CodigoDocente).IsRequired().HasMaxLength(20);
                entity.Property(d => d.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Apellido).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Email).HasMaxLength(150);
                entity.Property(d => d.Telefono).HasMaxLength(15);
                entity.Property(d => d.FechaRegistro).HasDefaultValueSql("GETDATE()");
            });

            // Configurar Carrera
            modelBuilder.Entity<Carrera>(entity =>
            {
                entity.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Codigo).IsRequired().HasMaxLength(20);
                entity.Property(c => c.FechaCreacion).HasDefaultValueSql("GETDATE()");
            });

            // Configurar PeriodoAcademico
            modelBuilder.Entity<PeriodoAcademico>(entity =>
            {
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(50);
            });

            // Configurar QuejaReclamo
            modelBuilder.Entity<QuejaReclamo>(entity =>
            {
                entity.Property(q => q.Tipo).IsRequired().HasMaxLength(50);
                entity.Property(q => q.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(q => q.Descripcion).IsRequired();
                entity.Property(q => q.Estado).HasMaxLength(20).HasDefaultValue("Pendiente");
                entity.Property(q => q.FechaCreacion).HasDefaultValueSql("GETDATE()");
            });
        }
    }
}