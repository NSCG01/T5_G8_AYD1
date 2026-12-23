namespace PideYa.Domain;

public class Producto
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = "";
    public decimal Precio { get; private set; }
    public bool Activo { get; private set; }

    private Producto() { }

    public Producto(string nombre, decimal precio, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(nombre) || precio <= 0)
            throw new ArgumentException("El producto requiere nombre y precio positivo.");
        Nombre = nombre;
        Precio = precio;
        Activo = activo;
    }
}
