using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaCitasMedicas.API.Modelos
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string HashContrasena { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Rol { get; set; } = string.Empty; // "Paciente", "Medico", "Admin"

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}

