namespace PideYa.Domain;

public enum EstadoPedido { Pendiente, Pagado, Listo }

public class Pedido
{
    private readonly List<LineaPedido> _lineas = [];
    public int Id { get; private set; }
    public string Carne { get; private set; } = "";
    public DateTime FechaUtc { get; private set; }
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Pendiente;
    public IReadOnlyCollection<LineaPedido> Lineas => _lineas;

    private Pedido() { }

    public Pedido(string carne, DateTime fechaUtc)
    {
        if (string.IsNullOrWhiteSpace(carne) || fechaUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("El pedido requiere carné y fecha UTC.");
        Carne = carne;
        FechaUtc = fechaUtc;
    }

    public void Agregar(Producto producto, int cantidad)
    {
        if (Estado != EstadoPedido.Pendiente || _lineas.Any(l => l.ProductoId == producto.Id))
            throw new InvalidOperationException("No se puede agregar esta línea.");
        _lineas.Add(new LineaPedido(producto, cantidad));
    }

    public decimal CalcularTotal() => _lineas.Sum(l => l.Subtotal());

    public void RegistrarPago()
    {
        if (Estado != EstadoPedido.Pendiente || _lineas.Count == 0)
            throw new InvalidOperationException("Solo un pedido pendiente con líneas puede pagarse.");
        Estado = EstadoPedido.Pagado;
    }

    public void MarcarListo()
    {
        if (Estado != EstadoPedido.Pagado)
            throw new InvalidOperationException("Solo un pedido pagado puede estar listo.");
        Estado = EstadoPedido.Listo;
    }
}
