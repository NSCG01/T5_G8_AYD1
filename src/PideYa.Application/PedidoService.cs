using PideYa.Domain;

namespace PideYa.Application;

public class PedidoService(IPedidoRepository repository, TimeProvider clock) : IPedidoService
{
    // El día de negocio corresponde a Guatemala, independientemente del servidor.
    private static readonly TimeZoneInfo Zona = TimeZoneInfo.FindSystemTimeZoneById("America/Guatemala");

    public async Task<IReadOnlyList<ProductoDto>> MenuAsync(CancellationToken ct) =>
        (await repository.ProductosActivosAsync(ct))
            .Select(p => new ProductoDto(p.Id, p.Nombre, p.Precio)).ToList();

    public async Task<int> CrearAsync(string carne, IReadOnlyList<SeleccionProducto> seleccion, CancellationToken ct)
    {
        if (seleccion.Count == 0 || seleccion.Count > 100 ||
            seleccion.Any(s => s.ProductoId <= 0 || s.Cantidad is < 0 or > 10) ||
            seleccion.Select(s => s.ProductoId).Distinct().Count() != seleccion.Count)
            throw new PedidoInvalidoException("Revise los productos y sus cantidades.");

        var elegidos = seleccion.Where(s => s.Cantidad > 0).ToList();
        if (elegidos.Count == 0)
            throw new PedidoInvalidoException("Seleccione al menos un producto.");

        var productos = (await repository.ProductosActivosAsync(ct)).ToDictionary(p => p.Id);
        if (seleccion.Any(s => !productos.ContainsKey(s.ProductoId)))
            throw new PedidoInvalidoException("El menú cambió. Revise los productos disponibles.");

        var pedido = new Pedido(carne, clock.GetUtcNow().UtcDateTime);
        foreach (var item in elegidos)
            pedido.Agregar(productos[item.ProductoId], item.Cantidad);
        return await repository.GuardarAsync(pedido, ct);
    }

    public async Task<IReadOnlyList<PedidoDto>> DelDiaAsync(string carne, CancellationToken ct)
    {
        var hoy = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Zona).Date;
        var inicio = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(hoy, DateTimeKind.Unspecified), Zona);
        var fin = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(hoy.AddDays(1), DateTimeKind.Unspecified), Zona);
        return (await repository.DelDiaAsync(carne, inicio, fin, ct))
            .Select(p => new PedidoDto(p.Id, Local(p.FechaUtc), p.Estado, p.CalcularTotal())).ToList();
    }

    public async Task<DetallePedidoDto?> DetalleAsync(int id, string carne, CancellationToken ct)
    {
        var p = await repository.PorIdYCarneAsync(id, carne, ct);
        return p is null ? null : new DetallePedidoDto(p.Id, Local(p.FechaUtc), p.Estado, p.CalcularTotal(),
            p.Lineas.Select(l => new LineaDto(l.NombreProducto, l.PrecioUnitario, l.Cantidad, l.Subtotal())).ToList());
    }

    private static DateTime Local(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zona);
}
