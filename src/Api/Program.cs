using Aplicacion;
using Infraestructura.Datos;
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
    var ServicioContexto = app.Services.GetRequiredService<ContextoAplicacion>();
    ServicioContexto.Database.EnsureDeleted();
    ServicioContexto.Database.EnsureCreated();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
