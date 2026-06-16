using Dominio.Compartido;
using Dominio.Departamentos;
using Infraestructura.Datos;

public class InicialnicializadorExtensions(ContextoAplicacion contexto)
{
    public async Task InicializarBaseDeDatos()
    {
        // CAMBIOS: Se eliminan las tablas y se vuelven a crear cada vez que se inicializa la base de datos.
        // Esta practica solo se realiza antes de tener datos reales en la base de datos, para evitar perder información importante.
        // En un entorno de producción, se recomienda utilizar migraciones para mantener la integridad de los datos.
        // Utilizando contexto.Database.Migrate() se aplican las migraciones pendientes sin eliminar los datos existentes.
        await contexto.Database.EnsureDeletedAsync();
        await contexto.Database.EnsureCreatedAsync();
        await this.Seed();
    }

    private async Task Seed()
    {
        // CAMBIOS: Se eliminan los datos de ejemplo y se agregan nuevos datos de ejemplo para poblar la base de datos.
        // Esto es útil para tener datos de prueba cada vez que se inicializa la base de datos, especialmente durante el desarrollo.
        // En un entorno de producción, se recomienda no utilizar este método o asegurarse de que solo se ejecute en entornos de desarrollo.
        var departamento1 = new Departamento(
            new Nombre("Departamento en el centro de la ciudad"),
            new Descripcion(
                "Un departamento acogedor ubicado en el corazón de la ciudad, cerca de tiendas, restaurantes y atracciones turísticas."
            ),
            new Direccion("Ecuador", "Manabí", "132511", "Manta", "Av. 1 de Mayo"),
            new Dinero(100m, Moneda.Dolar),
            new Dinero(20m, Moneda.Dolar),
            [
                Comodidad.WiFi,
                Comodidad.AireAcondicionado,
                Comodidad.Piscina,
                Comodidad.Estacionamiento,
                Comodidad.Gimnasio,
            ]
        );
        var departamento2 = new Departamento(
            new Nombre("Departamento con vista al mar"),
            new Descripcion(
                "Un departamento moderno con impresionantes vistas al mar, ideal para relajarse y disfrutar de la brisa marina."
            ),
            new Direccion("Ecuador", "Santa Elena", "132512", "Salinas", "Av. del Mar"),
            new Dinero(150m, Moneda.Dolar),
            new Dinero(30m, Moneda.Dolar),
            [
                Comodidad.WiFi,
                Comodidad.AireAcondicionado,
                Comodidad.Piscina,
                Comodidad.Estacionamiento,
            ]
        );
        contexto.Departamentos.AddRange(departamento1, departamento2);
        await contexto.SaveChangesAsync();
    }
}
