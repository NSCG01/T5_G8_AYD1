using Microsoft.EntityFrameworkCore;
using PideYa.Domain;

namespace PideYa.Infrastructure;

public static class DatosDemo
{
    public static async Task InicializarAsync(PideYaDb db, TimeProvider clock)
    {
        await db.Database.MigrateAsync();
        if (await db.Productos.AnyAsync()) return;

        await using var transaccion = await db.Database.BeginTransactionAsync();
        var cafe = new Producto("Café", 8m);
        var sandwich = new Producto("Sándwich", 18m);
        var fruta = new Producto("Fruta", 10m);
        db.Productos.AddRange(cafe, sandwich, fruta);
        await db.SaveChangesAsync();

        var ahora = clock.GetUtcNow().UtcDateTime;
        var zona = TimeZoneInfo.FindSystemTimeZoneById("America/Guatemala");
        var hoy = TimeZoneInfo.ConvertTimeFromUtc(ahora, zona).Date;
        var inicio = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(hoy, DateTimeKind.Unspecified), zona);
        var fechaListo = ahora.AddMinutes(-2) < inicio ? inicio : ahora.AddMinutes(-2);
        var fechaPendiente = ahora.AddMinutes(-1) < inicio ? inicio : ahora.AddMinutes(-1);
        var listo = new Pedido("20260001", fechaListo);
        listo.Agregar(cafe, 2);
        listo.Agregar(sandwich, 1);
        listo.RegistrarPago();
        listo.MarcarListo();
        var pendiente = new Pedido("20260001", fechaPendiente);
        pendiente.Agregar(fruta, 1);
        var otro = new Pedido("20260002", ahora);
        otro.Agregar(sandwich, 2);
        db.Pedidos.AddRange(listo, pendiente, otro);
        await db.SaveChangesAsync();
        await transaccion.CommitAsync();
    }
}
