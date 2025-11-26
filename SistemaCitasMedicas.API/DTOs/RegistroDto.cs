using System.ComponentModel.DataAnnotations;

namespace SistemaCitasMedicas.API.DTOs
{
    public class RegistroDto
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Contrasena { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = string.Empty; // "Paciente" o "Medico"

        // Para pacientes
        public string? Telefono { get; set; }
        public int? Edad { get; set; }

        // Para médicos
        public string? Especialidad { get; set; }
        public string? CedulaProfesional { get; set; }
        public string? HorariosDisponibles { get; set; }
    }
}

