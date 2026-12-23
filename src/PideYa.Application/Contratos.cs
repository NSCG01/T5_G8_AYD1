using PideYa.Domain;

namespace PideYa.Application;

public record SeleccionProducto(int ProductoId, int Cantidad);
public record ProductoDto(int Id, string Nombre, decimal Precio);
public record PedidoDto(int Id, DateTime FechaLocal, EstadoPedido Estado, decimal Total);
public record LineaDto(string Nombre, decimal PrecioUnitario, int Cantidad, decimal Subtotal);
public record DetallePedidoDto(int Id, DateTime FechaLocal, EstadoPedido Estado,
    decimal Total, IReadOnlyList<LineaDto> Lineas);

public interface IPedidoRepository
{
    Task<IReadOnlyList<Producto>> ProductosActivosAsync(CancellationToken ct);
    Task<int> GuardarAsync(Pedido pedido, CancellationToken ct);
    Task<IReadOnlyList<Pedido>> DelDiaAsync(string carne, DateTime inicioUtc, DateTime finUtc, CancellationToken ct);
    Task<Pedido?> PorIdYCarneAsync(int id, string carne, CancellationToken ct);
}

public interface IPedidoService
{
    Task<IReadOnlyList<ProductoDto>> MenuAsync(CancellationToken ct);
    Task<int> CrearAsync(string carne, IReadOnlyList<SeleccionProducto> seleccion, CancellationToken ct);
    Task<IReadOnlyList<PedidoDto>> DelDiaAsync(string carne, CancellationToken ct);
    Task<DetallePedidoDto?> DetalleAsync(int id, string carne, CancellationToken ct);
}

public class PedidoInvalidoException(string message) : Exception(message);
