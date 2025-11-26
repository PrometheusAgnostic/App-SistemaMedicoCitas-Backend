using Microsoft.AspNetCore.Mvc;
using SistemaCitasMedicas.API.DTOs;
using SistemaCitasMedicas.API.Servicios;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SistemaCitasMedicas.API.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    public class ControladorAutenticacion : ControllerBase
    {
        //inyecciones de dependencias del servicio de autenticacion y la configuracion(para poder aplicar JWT)
        private readonly ServicioAutenticacion _servicioAutenticacion;
        private readonly IConfiguration _configuracion;

        public ControladorAutenticacion(ServicioAutenticacion servicioAutenticacion, IConfiguration configuracion)
        {
            _servicioAutenticacion = servicioAutenticacion;
            _configuracion = configuracion;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroDto registroDto)
        {
            //validacion del modelo
            if (!ModelState.IsValid)
            {
                //retornar 404 si el modelo no es valido
                return BadRequest(ModelState);
            }

            //ejecutar acccion de registrar usuario de manera asincrona
            var usuario = await _servicioAutenticacion.RegistrarAsync(registroDto);

            //validacion del usuario
            if (usuario == null)
            {
                return BadRequest(new { mensaje = "El correo o cedula profesional ya está registrado" });
            }

            //generar token del usuario a registrar
            var token = GenerarTokenJwt(usuario);

            //retornar 200 con el token y los datos del usuario(a excepcion de la contrasena, chin aqui hubiera usado el dto, pero pues x)
            return Ok(new
            {
                token,
                usuario = new
                {
                    id = usuario.Id,
                    nombre = usuario.Nombre,
                    correo = usuario.Correo,
                    rol = usuario.Rol
                }
            });
        }

        [HttpPost("iniciar-sesion")]
        public async Task<IActionResult> IniciarSesion([FromBody] InicioSesionDto inicioSesionDto)
        {
            // Validar el modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Intentar iniciar sesion con las credenciales recibidas
            var usuario = await _servicioAutenticacion.IniciarSesionAsync(inicioSesionDto);

            if (usuario == null)
            {
                //retoronar 401 si las credenciales son invalidas
                return Unauthorized(new { mensaje = "Credenciales inválidas" });
            }

            //generar token JWT para el usuario autenticado
            var token = GenerarTokenJwt(usuario);

            return Ok(new
            {
                token,
                usuario = new
                {
                    id = usuario.Id,
                    nombre = usuario.Nombre,
                    correo = usuario.Correo,
                    rol = usuario.Rol
                }
            });
        }

        // Acceso rapido sin registro - usuarios de prueba
        [HttpPost("acceso-rapido")]
        public async Task<IActionResult> AccesoRapido([FromBody] AccesoRapidoDto dto)
        {
            //validar el rol recibido
            if (string.IsNullOrEmpty(dto.Rol))
            {
                return BadRequest(new { mensaje = "El rol es requerido" });
            }

            //obtener los usuarios de prueba precargados en el servicio 
            var usuario = await _servicioAutenticacion.ObtenerUsuarioPruebaAsync(dto.Rol);

            //validar el usuario y que tenga un rol valido
            if (usuario == null)
            {
                return BadRequest(new { mensaje = "Rol inválido. Use: Paciente, Medico o Admin" });
            }

            //generar token para usuario de prueba( realmente esto no es necesario al ser de prueba, pero es para mantener consistencia)
            var token = GenerarTokenJwt(usuario);

            return Ok(new
            {
                token,
                usuario = new
                {
                    id = usuario.Id,
                    nombre = usuario.Nombre,
                    correo = usuario.Correo,
                    rol = usuario.Rol
                }
            });
        }

        //metodo para generar el token, es necesario obtener el usuario 
        private string GenerarTokenJwt(Modelos.Usuario usuario)
        {
            //crear el encriptado del token con la clave secreta definida en appsettings.json
            var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuracion["Jwt:Clave"] ?? "TuClaveSuperSecretaParaGenerarTokensJWT123456789"));
            var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256); //encriptacion HMAC SHA256

            //definir las reclamaciones del token (informacion del usuario), notese que aqui no se incluye la contrasena debido a temas de seguridad
            var reclamaciones = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            //crear el token JWT con la informacion definida
            var token = new JwtSecurityToken(
                issuer: _configuracion["Jwt:Emisor"] ?? "SistemaCitasMedicas", //quien emite el token
                audience: _configuracion["Jwt:Audiencia"] ?? "SistemaCitasMedicas", //quien recibe el token
                claims: reclamaciones, //informacion del usuario
                expires: DateTime.Now.AddDays(7), //tiempo de expiracion del token 
                signingCredentials: credenciales); //credenciales de encriptacion

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}