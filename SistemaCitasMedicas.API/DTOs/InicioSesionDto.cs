using System.ComponentModel.DataAnnotations;

namespace SistemaCitasMedicas.API.DTOs
{
    public class InicioSesionDto
    {
        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Contrasena { get; set; } = string.Empty;
    }
}

