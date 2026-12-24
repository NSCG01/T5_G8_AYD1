using Microsoft.EntityFrameworkCore;
using PideYa.Domain;

namespace PideYa.Infrastructure;

public class PideYaDb(DbContextOptions<PideYaDb> options) : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<LineaPedido> Lineas => Set<LineaPedido>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Producto>(e =>
        {
            e.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
            e.Property(p => p.Precio).HasPrecision(10, 2);
        });
        b.Entity<Pedido>(e =>
        {
            e.Property(p => p.Carne).HasMaxLength(12).IsRequired();
            e.Property(p => p.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(p => new { p.Carne, p.FechaUtc });
            e.HasMany(p => p.Lineas).WithOne().HasForeignKey(l => l.PedidoId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(p => p.Lineas).HasField("_lineas").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        b.Entity<LineaPedido>(e =>
        {
            e.Property(l => l.NombreProducto).HasMaxLength(100).IsRequired();
            e.Property(l => l.PrecioUnitario).HasPrecision(10, 2);
            e.HasOne<Producto>().WithMany().HasForeignKey(l => l.ProductoId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
