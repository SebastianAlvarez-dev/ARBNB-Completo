namespace Dominio.Departamentos;

public record Direccion(
    string Pais,
    string Provincia,
    string CodigoPostal,
    string Ciudad,
    string Calle
)
{
    public string Valor =>
        $"{this.Calle}, {this.Ciudad}, {this.Provincia}, {this.CodigoPostal}, {this.Pais}";

    public static Direccion FromValor(string valor)
    {
        var partes = valor.Split(", ");
        if (partes.Length != 5)
            throw new ArgumentException("El formato de la dirección es incorrecto.");
        return new Direccion(partes[4], partes[2], partes[3], partes[1], partes[0]);
    }
}
