using System.ComponentModel.DataAnnotations;

namespace SistemaCitasMedicas.API.DTOs
{
    public class CitaDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public string NombrePaciente { get; set; } = string.Empty;
        public int MedicoId { get; set; }
        public string NombreMedico { get; set; } = string.Empty;
        public string EspecialidadMedico { get; set; } = string.Empty;
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraCita { get; set; }
        public string? Motivo { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    public class CrearCitaDto
    {
        [Required]
        public int MedicoId { get; set; }

        [Required]
        public DateTime FechaCita { get; set; }

        [Required]
        public TimeSpan HoraCita { get; set; }

        public string? Motivo { get; set; }
    }

    public class ActualizarCitaDto
    {
        public int? MedicoId { get; set; }
        public DateTime? FechaCita { get; set; }
        public TimeSpan? HoraCita { get; set; }
        public string? Motivo { get; set; }
        public string? Estado { get; set; }
    }
}

