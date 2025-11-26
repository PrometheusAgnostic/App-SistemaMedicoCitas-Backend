using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaCitasMedicas.API.Datos;
using SistemaCitasMedicas.API.DTOs;
using SistemaCitasMedicas.API.Modelos;
using System.Security.Claims;

namespace SistemaCitasMedicas.API.Controladores
{
    [ApiController]
    [Route("api/[controller]")] //es la url/endpoint para acceder a este controlador, en swagger se vera como /api/controladorcitas
    [Authorize] // Requiere autenticacion para todos los endpoints
    public class ControladorCitas : ControllerBase
    {
        private readonly ContextoAplicacion _contexto;

        public ControladorCitas(ContextoAplicacion contexto)
        {
            _contexto = contexto;
        }

        // RF-02: Solicitar cita medica
        [HttpPost]
        public async Task<IActionResult> CrearCita([FromBody] CrearCitaDto dto) //se obtiene el dto del cuerpo de la peticion(request usuario)
        {
            //los claims son para obtener info del usuario autenticado
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var rolUsuario = User.FindFirst(ClaimTypes.Role)!.Value;

            // Solo pacientes pueden crear citas
            if (rolUsuario != "Paciente")
            {
                //retornar un estado de prohibido si el rol no es paciente
                return Forbid();
            }

            // Obtener paciente actual
            var paciente = await _contexto.Pacientes.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (paciente == null)
            {
                return NotFound(new { mensaje = "Paciente no encontrado" });
            }

            // Verificar disponibilidad comparar datos bd y request
            var citaExistente = await _contexto.Citas
                .FirstOrDefaultAsync(c => c.MedicoId == dto.MedicoId &&
                    c.FechaCita.Date == dto.FechaCita.Date &&
                    c.HoraCita == dto.HoraCita &&
                    c.Estado != "Cancelada");

            if (citaExistente != null)
            {
                return BadRequest(new { mensaje = "El horario seleccionado no esta disponible" });
            }

            //crear nueva cita
            var cita = new Cita
            {
                PacienteId = paciente.Id,
                MedicoId = dto.MedicoId,
                FechaCita = dto.FechaCita,
                HoraCita = dto.HoraCita,
                Motivo = dto.Motivo,
                Estado = "Programada",
                FechaCreacion = DateTime.UtcNow
            };

            //aplicar en la bd
            _contexto.Citas.Add(cita);
            await _contexto.SaveChangesAsync(); //guardar cambios en la bd

            var citaDto = await ObtenerCitaDto(cita.Id); //obtener la cita creada en formato dto para retornar
            return CreatedAtAction(nameof(ObtenerCita), new { id = cita.Id }, citaDto); //retornar 201 con la cita creada lista para renderizar en el front
        }

        // RF-06: Listado de citas por dia
        [HttpGet("por-fecha")]
        public async Task<IActionResult> ObtenerCitasPorFecha([FromQuery] DateTime fecha) //aqui se obtiene la fecha desde la query de la peticion
        {

            //query para obtener las citas de la fecha especificada
            var citas = await _contexto.Citas
                .Include(c => c.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(c => c.Medico)
                    .ThenInclude(m => m.Usuario)
                .Where(c => c.FechaCita.Date == fecha.Date)
                .OrderBy(c => c.HoraCita)
                .Select(c => new CitaDto
                {
                    Id = c.Id,
                    PacienteId = c.PacienteId,
                    NombrePaciente = c.Paciente.Usuario.Nombre,
                    MedicoId = c.MedicoId,
                    NombreMedico = c.Medico.Usuario.Nombre,
                    EspecialidadMedico = c.Medico.Especialidad,
                    FechaCita = c.FechaCita,
                    HoraCita = c.HoraCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado
                })
                .ToListAsync(); // Ejecutar la consulta y obtener la lista de citas

            return Ok(citas); // Retornar la lista de citas en la respuesta
        }

        // RF-04: Vista de citas por medico
        [HttpGet("por-medico/{medicoId}")]
        public async Task<IActionResult> ObtenerCitasPorMedico(int medicoId) //aqui se obtiene el id del medico desde la url de la peticion
        {
            //claims
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var rolUsuario = User.FindFirst(ClaimTypes.Role)!.Value;

            // Verificar que el medico solo vea sus propias citas, o que sea admin
            if (rolUsuario == "Medico")
            {
                var medico = await _contexto.Medicos.FirstOrDefaultAsync(m => m.UsuarioId == usuarioId);
                if (medico == null || medico.Id != medicoId)
                {
                    return Forbid();
                }
            }
            else if (rolUsuario != "Admin")
            {
                return Forbid();
            }

            //no es compleja, solo es una consulta a la bd para obtener las citas del medico especificado haciendo 
            // uso del id del medico que viene en la url, ordenadas por fecha y hora, y luego se proyectan a un dto para retornar( puro joins)
            var citas = await _contexto.Citas
                .Include(c => c.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(c => c.Medico)
                    .ThenInclude(m => m.Usuario)
                .Where(c => c.MedicoId == medicoId)
                .OrderBy(c => c.FechaCita)
                .ThenBy(c => c.HoraCita)
                .Select(c => new CitaDto
                {
                    Id = c.Id,
                    PacienteId = c.PacienteId,
                    NombrePaciente = c.Paciente.Usuario.Nombre,
                    MedicoId = c.MedicoId,
                    NombreMedico = c.Medico.Usuario.Nombre,
                    EspecialidadMedico = c.Medico.Especialidad,
                    FechaCita = c.FechaCita,
                    HoraCita = c.HoraCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado
                })
                .ToListAsync();

            return Ok(citas);
        }

        // Obtener citas del paciente actual
        [HttpGet("mis-citas")]
        public async Task<IActionResult> ObtenerMisCitas() //el paciente actual se obtiene de los claims del usuario autenticado, automaticamente gracias a la autenticacion
        {
            //claims
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var rolUsuario = User.FindFirst(ClaimTypes.Role)!.Value;

            //solo pacientes pueden ver sus citas
            if (rolUsuario != "Paciente")
            {
                return Forbid();
            }

            var paciente = await _contexto.Pacientes.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);
            if (paciente == null)
            {
                return NotFound(); //enviar 404 si no se encuentra el paciente
            }

            //consulta para obtener las citas del paciente actual
            var citas = await _contexto.Citas
                .Include(c => c.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(c => c.Medico)
                    .ThenInclude(m => m.Usuario)
                .Where(c => c.PacienteId == paciente.Id) //aqui ta el filtro por paciente y actual
                .OrderBy(c => c.FechaCita)
                .ThenBy(c => c.HoraCita) //si todo esta bien, ordenar por fecha y hora
                .Select(c => new CitaDto
                {
                    Id = c.Id,
                    PacienteId = c.PacienteId,
                    NombrePaciente = c.Paciente.Usuario.Nombre,
                    MedicoId = c.MedicoId,
                    NombreMedico = c.Medico.Usuario.Nombre,
                    EspecialidadMedico = c.Medico.Especialidad,
                    FechaCita = c.FechaCita,
                    HoraCita = c.HoraCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado
                })
                .ToListAsync();

            return Ok(citas); //retornar las citas del paciente actual
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCita(int id) //aqui se obtiene el id de la cita desde la url de la peticion sirve pa enlistar en el front
        {
            var citaDto = await ObtenerCitaDto(id);
            if (citaDto == null)
            {
                return NotFound();
            }
            return Ok(citaDto);
        }

        // RF-05: Modificar o eliminar citas (solo admin)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizarCita(int id, [FromBody] ActualizarCitaDto dto)
        {
            var cita = await _contexto.Citas.FindAsync(id);
            if (cita == null)
            {
                return NotFound(); //si no se encuentra la cita, retornar 404
            }

            // Verificar disponibilidad si se cambia medico, fecha o hora
            if (dto.MedicoId.HasValue || dto.FechaCita.HasValue || dto.HoraCita.HasValue)
            {
                var medicoId = dto.MedicoId ?? cita.MedicoId; //si no se cambia, usar el existente
                var fecha = dto.FechaCita ?? cita.FechaCita;
                var hora = dto.HoraCita ?? cita.HoraCita;

                var citaExistente = await _contexto.Citas //verificar si ya existe una cita con esos datos
                    .FirstOrDefaultAsync(c => c.Id != id &&
                        c.MedicoId == medicoId &&
                        c.FechaCita.Date == fecha.Date &&
                        c.HoraCita == hora &&
                        c.Estado != "Cancelada");

                if (citaExistente != null)
                {
                    return BadRequest(new { mensaje = "El horario seleccionado no está disponible" }); //retornar error si ya existe
                }
            }
            // Actualizar los campos si se proporcionan en el DTO
            //si el dto tiene valor, actualizar el campo correspondiente en la cita
            //si no, dejarlo igual
            // asi se evita sobreescribir con valores nulos
            if (dto.MedicoId.HasValue) cita.MedicoId = dto.MedicoId.Value; 
            if (dto.FechaCita.HasValue) cita.FechaCita = dto.FechaCita.Value;
            if (dto.HoraCita.HasValue) cita.HoraCita = dto.HoraCita.Value;
            if (dto.Motivo != null) cita.Motivo = dto.Motivo;
            if (dto.Estado != null) cita.Estado = dto.Estado;
            cita.FechaActualizacion = DateTime.UtcNow;

            await _contexto.SaveChangesAsync(); //guardar cambios en la bd

            var citaDto = await ObtenerCitaDto(cita.Id);
            return Ok(citaDto); //retornar la cita actualizada
        }

        [HttpDelete("{id}")] //ojo , solo admin puede eliminar citas
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarCita(int id) //aqui se obtiene el id de la cita desde la url de la peticion
        {
            var cita = await _contexto.Citas.FindAsync(id); //obtener la cita de la bd que tenga el id
            if (cita == null)
            {
                return NotFound();
            }

            _contexto.Citas.Remove(cita); //facil jeje
            await _contexto.SaveChangesAsync(); //guardar cambios en la bd

            return NoContent(); //retornar 204 sin contenido renderizable en front
        }

        private async Task<CitaDto?> ObtenerCitaDto(int id) //metodo privado para obtener una cita en formato dto
        {
            //consulta a la bd para obtener la cita con el id especificado y proyectarla a un dto
            return await _contexto.Citas
                .Include(c => c.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(c => c.Medico)
                    .ThenInclude(m => m.Usuario)
                .Where(c => c.Id == id)
                .Select(c => new CitaDto
                {
                    Id = c.Id,
                    PacienteId = c.PacienteId,
                    NombrePaciente = c.Paciente.Usuario.Nombre,
                    MedicoId = c.MedicoId,
                    NombreMedico = c.Medico.Usuario.Nombre,
                    EspecialidadMedico = c.Medico.Especialidad,
                    FechaCita = c.FechaCita,
                    HoraCita = c.HoraCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado
                })
                .FirstOrDefaultAsync(); //retornar la cita o null si no se encuentra
        }
    }
}

