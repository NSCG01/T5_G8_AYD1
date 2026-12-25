using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

public class CuentaController : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Entrar() => View(new EntrarVm());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrar(EntrarVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, vm.Carne)], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToAction("Crear", "Pedidos");
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Entrar));
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Error() => Problem("Ocurrió un error al procesar la solicitud.");
}
