using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PideYa.Web.Models;

public class EntrarVm
{
    [Required(ErrorMessage = "Ingrese su carné.")]
    [RegularExpression(@"^[0-9]{4,12}$", ErrorMessage = "Use de 4 a 12 dígitos.")]
    public string Carne { get; set; } = "";
}

public class CrearPedidoVm
{
    public List<ProductoEntradaVm> Productos { get; set; } = [];
}

public class ProductoEntradaVm
{
    [Range(1, int.MaxValue)]
    public int ProductoId { get; set; }

    [Range(0, 10, ErrorMessage = "La cantidad debe ser de 0 a 10.")]
    public int Cantidad { get; set; }

    [BindNever]
    public string Nombre { get; set; } = "";

    [BindNever]
    public decimal Precio { get; set; }
}
