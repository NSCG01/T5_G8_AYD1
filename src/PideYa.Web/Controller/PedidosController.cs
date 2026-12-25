using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PideYa.Application;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

[Authorize]
public class PedidosController(IPedidoService pedidos) : Controller
{
    private string Carne => User.Identity!.Name!;

    [HttpGet]
    public async Task<IActionResult> Crear(CancellationToken ct)
    {
        var menu = await pedidos.MenuAsync(ct);
        return View(new CrearPedidoVm
        {
            Productos = menu.Select(p => new ProductoEntradaVm
            {
                ProductoId = p.Id, Nombre = p.Nombre, Precio = p.Precio
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearPedidoVm vm, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var id = await pedidos.CrearAsync(Carne, vm.Productos
                    .Select(p => new SeleccionProducto(p.ProductoId, p.Cantidad)).ToList(), ct);
                return RedirectToAction(nameof(Detalle), new { id });
            }
            catch (PedidoInvalidoException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        // Los nombres y precios siempre se recuperan del servidor.
        var menu = await pedidos.MenuAsync(ct);
        var cantidades = vm.Productos.GroupBy(p => p.ProductoId)
            .ToDictionary(g => g.Key, g => g.First().Cantidad);
        vm.Productos = menu.Select(p => new ProductoEntradaVm
        {
            ProductoId = p.Id, Nombre = p.Nombre, Precio = p.Precio,
            Cantidad = cantidades.GetValueOrDefault(p.Id)
        }).ToList();
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> MisPedidos(CancellationToken ct) =>
        View(await pedidos.DelDiaAsync(Carne, ct));

    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var pedido = await pedidos.DetalleAsync(id, Carne, ct);
        return pedido is null ? NotFound() : View(pedido);
    }
}