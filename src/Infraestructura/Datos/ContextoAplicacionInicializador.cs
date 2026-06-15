// using Microsoft.Extensions.DependencyInjection;

// public static class InicialnicializadorExtensions
// {
//     public static async Task InicializarBaseDeDatos(this WebApplication app)
//     {
//         using var scope = app.Services.CreateScope();
//         var servicios = scope.ServiceProvider;
//         var contexto = servicios.GetRequiredService<ContextoAplicacion>();
//         ContextoAplicacionInicializador.Inicializar(contexto);
//     }
// }