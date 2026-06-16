namespace Dominio.Abstracciones;

public abstract record Enumerador
{
    protected Enumerador(string nombre, int valor)
    {
        this.Nombre = nombre;
        this.Valor = valor;
    }

    public int Valor { get; }
    public string Nombre { get; }
}
