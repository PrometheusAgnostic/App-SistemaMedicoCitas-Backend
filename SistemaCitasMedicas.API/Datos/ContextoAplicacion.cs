using Microsoft.EntityFrameworkCore;
using SistemaCitasMedicas.API.Modelos;

namespace SistemaCitasMedicas.API.Datos
{
    public class ContextoAplicacion : DbContext
    {
        public ContextoAplicacion(DbContextOptions<ContextoAplicacion> opciones)
            : base(opciones)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(ModelBuilder constructorModelo)
        {
            base.OnModelCreating(constructorModelo);

            // Configurar relaciones para evitar cascadas múltiples
            constructorModelo.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            constructorModelo.Entity<Cita>()
                .HasOne(c => c.Medico)
                .WithMany(m => m.Citas)
                .HasForeignKey(c => c.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice único para evitar citas duplicadas
            constructorModelo.Entity<Cita>()
                .HasIndex(c => new { c.MedicoId, c.FechaCita, c.HoraCita })
                .IsUnique();
        }
    }
}

