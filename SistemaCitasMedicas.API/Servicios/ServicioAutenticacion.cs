using BCrypt.Net;
using SistemaCitasMedicas.API.Datos;
using SistemaCitasMedicas.API.Modelos;
using SistemaCitasMedicas.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace SistemaCitasMedicas.API.Servicios
{
    //Este servicio nos servira para utilizar los servicios de auth-jwt en las apis
    public class ServicioAutenticacion
    {
        //se inyecta la dependencia el context para aplicar configuracion en el repositorio(data-bd)
        private readonly ContextoAplicacion _contexto;
        //aplicar auten
        private readonly IConfiguration _configuracion;

        public ServicioAutenticacion(ContextoAplicacion contexto, IConfiguration configuracion)
        {
            _contexto = contexto;
            _configuracion = configuracion;
        }


        //funcion asincrona para ejecutar el registro del usuario 
        public async Task<Usuario?> RegistrarAsync(RegistroDto registroDto)
        {
            // Verificar si el correo ya existe
            if (await _contexto.Usuarios.AnyAsync(u => u.Correo == registroDto.Correo))
            {
                return null;
            }

            // Crear usuario
            var usuario = new Usuario
            {
                Nombre = registroDto.Nombre,
                Correo = registroDto.Correo,
                HashContrasena = BCrypt.Net.BCrypt.HashPassword(registroDto.Contrasena),
                Rol = registroDto.Rol,
                FechaCreacion = DateTime.UtcNow
            };

            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();

            // Crear perfil según el rol
            if (registroDto.Rol == "Paciente")
            {
                var paciente = new Paciente
                {
                    UsuarioId = usuario.Id,
                    Telefono = registroDto.Telefono ?? string.Empty,
                    Edad = registroDto.Edad ?? 0,
                    FechaCreacion = DateTime.UtcNow
                };
                _contexto.Pacientes.Add(paciente);
            }
            else if (registroDto.Rol == "Medico")
            {
                // Verificar si la cedula profesional ya existe
                if (await _contexto.Medicos.AnyAsync(m => m.CedulaProfesional == registroDto.CedulaProfesional))
                {
                    _contexto.Usuarios.Remove(usuario);
                    await _contexto.SaveChangesAsync();
                    return null;
                }

                var medico = new Medico
                {
                    UsuarioId = usuario.Id,
                    Especialidad = registroDto.Especialidad ?? string.Empty,
                    CedulaProfesional = registroDto.CedulaProfesional ?? string.Empty,
                    HorariosDisponibles = registroDto.HorariosDisponibles,
                    FechaCreacion = DateTime.UtcNow
                };
                _contexto.Medicos.Add(medico);
            }

            await _contexto.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario?> IniciarSesionAsync(InicioSesionDto inicioSesionDto)
        {
            var usuario = await _contexto.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == inicioSesionDto.Correo);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(inicioSesionDto.Contrasena, usuario.HashContrasena))
            {
                return null;
            }

            return usuario;
        }

        // Obtener usuario de prueba o crearlo si no existe
        public async Task<Usuario?> ObtenerUsuarioPruebaAsync(string rol)
        {
            // Usuarios de prueba predefinidos
            var usuariosPrueba = new Dictionary<string, (string correo, string nombre)>
            {
                { "Paciente", ("paciente@prueba.com", "Paciente de Prueba") },
                { "Medico", ("medico@prueba.com", "Dr. Médico de Prueba") },
                { "Admin", ("admin@prueba.com", "Administrador") }
            };

            if (!usuariosPrueba.ContainsKey(rol))
            {
                return null;
            }

            var (correo, nombre) = usuariosPrueba[rol];

            // Buscar si ya existe( en caso de lo pongan igual, pero no creo jajajajaj)
            var usuario = await _contexto.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo);

            if (usuario == null)
            {
                // Crear usuario de prueba
                usuario = new Usuario
                {
                    Nombre = nombre,
                    Correo = correo,
                    HashContrasena = BCrypt.Net.BCrypt.HashPassword("123456"), // Contraseña simple para pruebas
                    Rol = rol,
                    FechaCreacion = DateTime.UtcNow
                };

                _contexto.Usuarios.Add(usuario);
                await _contexto.SaveChangesAsync();

                // Crear perfil segun el rol
                if (rol == "Paciente")
                {
                    var paciente = new Paciente
                    {
                        UsuarioId = usuario.Id,
                        Telefono = "1234567890",
                        Edad = 30,
                        FechaCreacion = DateTime.UtcNow
                    };
                    _contexto.Pacientes.Add(paciente);
                }
                else if (rol == "Medico")
                {

                    var medico = new Medico
                    {
                        UsuarioId = usuario.Id,
                        Especialidad = "Medicina General",
                        CedulaProfesional = "CED-PRUEBA-001",
                        HorariosDisponibles = "{\"lunes\": \"09:00-17:00\", \"martes\": \"09:00-17:00\"}", 
                        FechaCreacion = DateTime.UtcNow
                    };
                    _contexto.Medicos.Add(medico);
                }

                await _contexto.SaveChangesAsync();
            }

            return usuario;
        }
    }
}

