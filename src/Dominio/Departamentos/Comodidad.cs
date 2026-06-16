using Dominio.Abstracciones;

namespace Dominio.Departamentos;

public abstract record Comodidad : Enumerador
{
    public static readonly Comodidad WiFi = new ComodidadWiFi();
    public static readonly Comodidad AireAcondicionado = new ComodidadAireAcondicionado();
    public static readonly Comodidad Estacionamiento = new ComodidadEstacionamiento();
    public static readonly Comodidad AceptaMascotas = new ComodidadAceptaMascotas();
    public static readonly Comodidad Piscina = new ComodidadPiscina();
    public static readonly Comodidad Gimnasio = new ComodidadGimnasio();
    public static readonly Comodidad Spa = new ComodidadSpa();
    public static readonly Comodidad Terraza = new ComodidadTerraza();
    public static readonly Comodidad VistaMontana = new ComodidadVistaMontana();
    public static readonly Comodidad VistaJardin = new ComodidadVistaJardin();

    private Comodidad(string nombre, int valor)
        : base(nombre, valor)
    {
    }

    public abstract decimal Porcentaje { get; }

    public static List<Comodidad> Lista =>
        new()
        {
            WiFi,
            AireAcondicionado,
            Estacionamiento,
            AceptaMascotas,
            Piscina,
            Gimnasio,
            Spa,
            Terraza,
            VistaMontana,
            VistaJardin
        };

    public static Comodidad DesdeValor(int valor)
    {
        return Lista.Single(a => a.Valor == valor);
    }

    public static Comodidad DesdeNombre(string nombre)
    {
        return Lista.Single(a => a.Nombre == nombre);
    }

    private record ComodidadWiFi : Comodidad
    {
        public ComodidadWiFi()
            : base(nameof(WiFi), 1)
        {
        }

        public override decimal Porcentaje => 0.05m;
    }

    private record ComodidadAireAcondicionado : Comodidad
    {
        public ComodidadAireAcondicionado()
            : base(nameof(AireAcondicionado), 2)
        {
        }

        public override decimal Porcentaje => 0.1m;
    }

    private record ComodidadEstacionamiento : Comodidad
    {
        public ComodidadEstacionamiento()
            : base(nameof(Estacionamiento), 3)
        {
        }

        public override decimal Porcentaje => 0.08m;
    }

    private record ComodidadAceptaMascotas : Comodidad
    {
        public ComodidadAceptaMascotas()
            : base(nameof(AceptaMascotas), 4)
        {
        }

        public override decimal Porcentaje => 0.12m;
    }

    private record ComodidadPiscina : Comodidad
    {
        public ComodidadPiscina()
            : base(nameof(Piscina), 5)
        {
        }

        public override decimal Porcentaje => 0.15m;
    }

    private record ComodidadGimnasio : Comodidad
    {
        public ComodidadGimnasio()
            : base(nameof(Gimnasio), 6)
        {
        }

        public override decimal Porcentaje => 0.1m;
    }

    private record ComodidadSpa : Comodidad
    {
        public ComodidadSpa()
            : base(nameof(Spa), 7)
        {
        }

        public override decimal Porcentaje => 0.2m;
    }

    private record ComodidadTerraza : Comodidad
    {
        public ComodidadTerraza()
            : base(nameof(Terraza), 8)
        {
        }

        public override decimal Porcentaje => 0.07m;
    }

    private record ComodidadVistaMontana : Comodidad
    {
        public ComodidadVistaMontana()
            : base(nameof(VistaMontana), 9)
        {
        }

        public override decimal Porcentaje => 0.1m;
    }

    private record ComodidadVistaJardin : Comodidad
    {
        public ComodidadVistaJardin()
            : base(nameof(VistaJardin), 10)
        {
        }

        public override decimal Porcentaje => 0.08m;
    }
}