using Microsoft.EntityFrameworkCore;
using PideYa.Application;
using PideYa.Domain;

namespace PideYa.Infrastructure;

public class PedidoRepositoryEf(PideYaDb db) : IPedidoRepository
{
    public async Task<IReadOnlyList<Producto>> ProductosActivosAsync(CancellationToken ct) =>
        await db.Productos.AsNoTracking().Where(p => p.Activo).OrderBy(p => p.Nombre).ToListAsync(ct);

    public async Task<int> GuardarAsync(Pedido pedido, CancellationToken ct)
    {
        db.Pedidos.Add(pedido);
        await db.SaveChangesAsync(ct);
        return pedido.Id;
    }

    public async Task<IReadOnlyList<Pedido>> DelDiaAsync(string carne, DateTime inicioUtc, DateTime finUtc, CancellationToken ct) =>
        await db.Pedidos.AsNoTracking().Include(p => p.Lineas)
            .Where(p => p.Carne == carne && p.FechaUtc >= inicioUtc && p.FechaUtc < finUtc)
            .OrderByDescending(p => p.FechaUtc).ThenByDescending(p => p.Id).ToListAsync(ct);

    public Task<Pedido?> PorIdYCarneAsync(int id, string carne, CancellationToken ct) =>
        db.Pedidos.AsNoTracking().Include(p => p.Lineas)
            .SingleOrDefaultAsync(p => p.Id == id && p.Carne == carne, ct);
}
