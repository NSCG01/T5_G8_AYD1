namespace PideYa.Domain;

public class LineaPedido
{
    public int Id { get; private set; }
    public int PedidoId { get; private set; }
    public int ProductoId { get; private set; }
    public string NombreProducto { get; private set; } = "";
    public decimal PrecioUnitario { get; private set; }
    public int Cantidad { get; private set; }

    private LineaPedido() { }

    internal LineaPedido(Producto producto, int cantidad)
    {
        if (!producto.Activo || cantidad is < 1 or > 10)
            throw new ArgumentException("Seleccione un producto activo y de 1 a 10 unidades.");
        ProductoId = producto.Id;
        NombreProducto = producto.Nombre;
        PrecioUnitario = producto.Precio;
        Cantidad = cantidad;
    }

    public decimal Subtotal() => PrecioUnitario * Cantidad;
}
