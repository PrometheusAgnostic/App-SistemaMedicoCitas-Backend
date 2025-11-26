using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaCitasMedicas.API.Datos;
using System.Security.Claims;

namespace SistemaCitasMedicas.API.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ControladorMedicos : ControllerBase
    {
        //pa q explicarlo, ya saben q es la inyeccion del context pa la bd ;P
        private readonly ContextoAplicacion _contexto;

        public ControladorMedicos(ContextoAplicacion contexto)
        {
            _contexto = contexto;
        }

        // RF-03: Consultar disponibilidad de medicos
        [HttpGet]
        public async Task<IActionResult> ObtenerMedicos()
        {
            /*
             *  igual, esto es para obtener los medicos, el include en caso de haya duda es para
             *  manejar directamente el usuario y que no se pierda info
             */
            var medicos = await _contexto.Medicos
                .Include(m => m.Usuario)
                .Select(m => new
                {
                    id = m.Id,
                    nombre = m.Usuario.Nombre,
                    correo = m.Usuario.Correo,
                    especialidad = m.Especialidad,
                    cedulaProfesional = m.CedulaProfesional,
                    horariosDisponibles = m.HorariosDisponibles
                })
                .ToListAsync();

            return Ok(medicos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerMedico(int id)
        {
            /* 
             * igual, pero con la condicion del id, esto va a servir para obtener medico x medico
             * cuando el admin los liste, sin esto solo obtendrian los medicos en general
             */
            var medico = await _contexto.Medicos
                .Include(m => m.Usuario)
                .Where(m => m.Id == id)
                .Select(m => new
                {
                    id = m.Id,
                    nombre = m.Usuario.Nombre,
                    correo = m.Usuario.Correo,
                    especialidad = m.Especialidad,
                    cedulaProfesional = m.CedulaProfesional,
                    horariosDisponibles = m.HorariosDisponibles
                })
                .FirstOrDefaultAsync();

            if (medico == null)
            {
                return NotFound();
            }

            return Ok(medico);
        }

        // RF-03: Actualizar disponibilidad (solo el medico mismo)
        [HttpPut("{id}/disponibilidad")]
        public async Task<IActionResult> ActualizarDisponibilidad(int id, [FromBody] string horariosDisponibles) //aqui se recibe lo del usuario
            //[FromBody] sirve para capturar los datos del request(la entrada de datos)
        {
           //lo que se necesita para actualizar
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var rolUsuario = User.FindFirst(ClaimTypes.Role)!.Value;

            var medico = await _contexto.Medicos.FindAsync(id);
            if (medico == null)
            {
                return NotFound();
            }

            // Solo el medico puede actualizar su propia disponibilidad, o el admin(no aplica aqui)
            if (rolUsuario == "Medico" && medico.UsuarioId != usuarioId)
            {
                return Forbid();
            }

            // Actualizar los horarios disponibles
            medico.HorariosDisponibles = horariosDisponibles;
            await _contexto.SaveChangesAsync();

            return Ok(new { mensaje = "Disponibilidad actualizada correctamente" });
        }

        // Verificar disponibilidad de un medico en una fecha y hora espec
        [HttpGet("{id}/verificar-disponibilidad")]

        //esta parte es para verificar si el medico esta disponible en una fecha y hora especifica a partir de su id, fecha y hora que priviene en la consulta
        public async Task<IActionResult> VerificarDisponibilidad(int id, [FromQuery] DateTime fecha, [FromQuery] TimeSpan hora)
        {
            var estaDisponible = !await _contexto.Citas
                .AnyAsync(c => c.MedicoId == id &&
                    c.FechaCita.Date == fecha.Date &&
                    c.HoraCita == hora &&
                    c.Estado != "Cancelada");

            return Ok(new { disponible = estaDisponible });
        }
    }
}

