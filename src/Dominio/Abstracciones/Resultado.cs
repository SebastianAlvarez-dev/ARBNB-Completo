using System.Diagnostics.CodeAnalysis;

namespace Dominio.Abstracciones;

public class Resultado
{
    protected internal Resultado(bool esExitoso, Error error)
    {
        if (esExitoso && error != Error.Ninguno)
            throw new InvalidOperationException();

        if (!esExitoso && error == Error.Ninguno)
            throw new InvalidOperationException();

        this.EsExitoso = esExitoso;
        this.Error = error;
    }

    public bool EsExitoso { get; }

    public bool EsFallo => !this.EsExitoso;

    public Error Error { get; }

    public static Resultado Exito()
    {
        return new Resultado(true, Error.Ninguno);
    }

    public static Resultado Fallo(Error error)
    {
        return new Resultado(false, error);
    }

    public static Resultado<TValor> Exito<TValor>(TValor valor)
    {
        return new Resultado<TValor>(valor, true, Error.Ninguno);
    }

    public static Resultado<TValor> Fallo<TValor>(Error error)
    {
        return new Resultado<TValor>(default, false, error);
    }

    public static Resultado<TValor> Crear<TValor>(TValor? valor)
    {
        return valor is not null ? Exito(valor) : Fallo<TValor>(Error.ValorNulo);
    }
}

public class Resultado<TValor> : Resultado
{
    private readonly TValor? _valor;

    protected internal Resultado(TValor? valor, bool esExitoso, Error error)
        : base(esExitoso, error)
    {
        this._valor = valor;
    }

    [NotNull]
    public TValor Valor =>
        this.EsExitoso
            ? this._valor!
            : throw new InvalidOperationException(
                "No se puede acceder al valor de un resultado fallido."
            );

    public static implicit operator Resultado<TValor>(TValor? valor)
    {
        return Crear(valor);
    }
}
