using Microsoft.AspNetCore.Mvc;

namespace Albergue.Web.Controllers;

public class PaginasController : Controller
{
    public IActionResult ComoAdoptar() => View();
    public IActionResult Contacto() => View();
}