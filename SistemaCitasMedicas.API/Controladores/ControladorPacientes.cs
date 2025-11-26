using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaCitasMedicas.API.Datos;
using System.Security.Claims;

namespace SistemaCitasMedicas.API.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requiere autenticacion para todos los endpoints
    public class ControladorPacientes : ControllerBase
    {
        private readonly ContextoAplicacion _contexto;

        public ControladorPacientes(ContextoAplicacion contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")] // Solo Admin puede acceder a este endpoint
        //
        public async Task<IActionResult> ObtenerPacientes() //aqui no se necesitan parametros, porque se obtienen todos los pacientes desde la bd
        {
            var pacientes = await _contexto.Pacientes
                .Include(p => p.Usuario)
                .Select(p => new
                {
                    id = p.Id,
                    nombre = p.Usuario.Nombre,
                    correo = p.Usuario.Correo,
                    telefono = p.Telefono,
                    edad = p.Edad
                })
                .ToListAsync(); 

            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPaciente(int id) //aqui se necesita el id del paciente que se quiere obtener, porque se obtiene un paciente especifico desde la bd
        {
            //Claims para obtener info del usuario autenticado( ojo, siempre que vean claims, piensen en autenticacion y autorizacion)
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var rolUsuario = User.FindFirst(ClaimTypes.Role)!.Value;

            //consultita a la bd para obtener el paciente por id
            var paciente = await _contexto.Pacientes
                .Include(p => p.Usuario)
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    id = p.Id,
                    nombre = p.Usuario.Nombre,
                    correo = p.Usuario.Correo,
                    telefono = p.Telefono,
                    edad = p.Edad
                })
                .FirstOrDefaultAsync();

            if (paciente == null)
            {
                return NotFound(); //enviar 404 si no se encuentra el paciente
            }

            // Solo el paciente mismo o admin puede ver
            if (rolUsuario == "Paciente")
            {
                var pacienteActual = await _contexto.Pacientes.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);
                if (pacienteActual == null || pacienteActual.Id != id)
                {
                    return Forbid();
                }
            }

            return Ok(paciente); //retornar el paciente encontrado
        }
    }
}

