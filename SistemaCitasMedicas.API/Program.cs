using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using SistemaCitasMedicas.API.Datos;
using SistemaCitasMedicas.API.Servicios;

var constructor = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor
constructor.Services.AddControllers();
constructor.Services.AddEndpointsApiExplorer();
constructor.Services.AddSwaggerGen(c =>
{
    //usar swagger para documentar la API automaticamente se genera la documentacion gracias a los atributos y controladores
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Sistema de Citas Médicas", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme //tipo bearer para la autorizacion JWT debido a que se enviara en el header de la solicitud
    {
        Description = "Autorización JWT usando el esquema Bearer",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer" //indica que se usara el esquema bearer que es comun en JWT porque el token se envia en el header Authorization con el prefijo Bearer
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Base de datos
var cadenaConexion = constructor.Configuration.GetConnectionString("ConexionPorDefecto")
    ?? "Server=DESKTOP-UOBF50E\\SQLEXPRESS;Database=SistemaCitasMedicasDB;TrustServerCertificate=True;Integrated Security=True";
constructor.Services.AddDbContext<ContextoAplicacion>(opciones =>
    opciones.UseSqlServer(cadenaConexion));

// Autenticacion JWT
var claveJwt = constructor.Configuration["Jwt:Clave"] ?? "TuClaveSuperSecretaParaGenerarTokensJWT123456789";
var emisorJwt = constructor.Configuration["Jwt:Emisor"] ?? "SistemaCitasMedicas";
var audienciaJwt = constructor.Configuration["Jwt:Audiencia"] ?? "SistemaCitasMedicas";

constructor.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = emisorJwt,
            ValidAudience = audienciaJwt,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveJwt))
        };
    });

constructor.Services.AddAuthorization();

// Servicios
constructor.Services.AddScoped<ServicioAutenticacion>();

// CORS para permitir solicitudes desde la aplicación Vue.js,aun en duda de los puertos usados en desarrollo, o si debo permitir cualquiera,
// por ahora dejo estos dos puertos comunes y listos para ajustar despues si es necesario( si da el tiempo utilizo Vercel)

constructor.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirAplicacionVue", politica => //permiso al front para comunicarse con el back
    {
        politica.WithOrigins("http://localhost:5173", "http://localhost:8080") //puerto x defecto de vue, y el mio
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var aplicacion = constructor.Build();

// Configurar el pipeline de solicitudes HTTP el pipeline es la secuencia de componentes que procesan las solicitudes HTTP entrantes y generan respuestas HTTP salientes.
if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

// ❌ No redirigir a HTTPS en desarrollo
// aplicacion.UseHttpsRedirection();

aplicacion.UseCors("PermitirAplicacionVue");
aplicacion.UseAuthentication();
aplicacion.UseAuthorization();
aplicacion.MapControllers();

aplicacion.Run();

