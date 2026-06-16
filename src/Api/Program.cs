using Aplicacion;
using Infraestructura;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AgregarAplicacion();
builder.Services.AgregarInfraestructura(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // CAMBIOS: Se resuelve el llamado a la inicialización de la base de datos desde aquí, para evitar que se ejecute cada vez que se hace una petición al endpoint.
    using var scope = app.Services.CreateScope();
    var inicializador = scope.ServiceProvider.GetRequiredService<InicialnicializadorExtensions>();
    await inicializador.InicializarBaseDeDatos();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
