using System.Text.Json.Serialization;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Convertidores;
using PruebaTecnica.Api.Extensiones;
using PruebaTecnica.Api.Interceptores;
using PruebaTecnica.Aplicacion.InyeccionDependencias;
using PruebaTecnica.Infraestructura.InyeccionDependencias;
using PruebaTecnica.Infraestructura.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.CargarArchivoLocal();
var telemetria = ConfiguracionTelemetria.Leer(builder.Configuration);
if (telemetria is not null)
    builder.AgregarTelemetria(telemetria);

var servicios = builder.Services;

servicios.AddControllers(opciones =>
{
    // FluentValidation ya define los campos obligatorios y sus mensajes en español.
    opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
}).AddJsonOptions(opciones =>
{
    opciones.JsonSerializerOptions.Converters.Add(new ConvertidorTipoDocumento());
    opciones.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    opciones.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});
servicios.AddProblemDetails(opciones => opciones.CustomizeProblemDetails = contexto =>
{
    if (contexto.ProblemDetails is HttpValidationProblemDetails validacion)
        validacion.NormalizarErroresDeEntrada();
    else if (contexto.ProblemDetails.Status == StatusCodes.Status415UnsupportedMediaType)
    {
        contexto.ProblemDetails.Title = "Formato de solicitud no admitido";
        contexto.ProblemDetails.Detail = "Envíe la solicitud con el tipo de contenido application/json.";
    }

    contexto.ProblemDetails.IncluirRespuestaGeneral();
});
servicios.AddExceptionHandler<ManejadorErrores>();
servicios.AgregarCapaAplicacion();
servicios.AgregarCapaInfraestructura();
servicios.AgregarSeguridadJwt(builder.Configuration, builder.Environment);
servicios.AgregarSwaggerConJwt();

var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];
servicios.AddCors(opciones => opciones.AddDefaultPolicy(politica =>
    politica.WithOrigins(origenes).WithHeaders("Content-Type", "Authorization").WithMethods("GET", "POST")));

var app = builder.Build();
await using (var alcance = app.Services.CreateAsyncScope())
{
    var inicializacion = alcance.ServiceProvider.GetRequiredService<IServicioInicializacion>();
    await inicializacion.InicializarAsync();
}

if (telemetria is not null)
    app.UsarRegistroPeticiones();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else if (!app.Configuration.GetValue<bool>("HttpsEnBalanceador"))
{
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapearSondas();
app.Run();

/// <summary>Expone el punto de entrada de la API a las pruebas de integración.</summary>
public partial class Program;
