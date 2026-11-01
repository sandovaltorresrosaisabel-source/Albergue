using System.Text.Json;
using Albergue.Web.Filters;
using Albergue.Web.Models;
using Albergue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Albergue.Web.Controllers;

[SoloAdmin]
public class AdminController : Controller
{
    private readonly IHttpClientFactory _factory;
    public AdminController(IHttpClientFactory factory) => _factory = factory;

    private HttpClient Api() => _factory.CreateClient("api").ConToken(HttpContext);

    private static readonly JsonSerializerOptions Opt = new() { PropertyNameCaseInsensitive = true };

    // ---------- Solicitudes ----------
    public async Task<IActionResult> Solicitudes()
    {
        var resp = await Api().GetAsync("api/Solicitudes");
        if (!resp.IsSuccessStatusCode)
        {
            ViewBag.Error = "No se pudieron cargar las solicitudes.";
            return View(new List<JsonElement>());
        }
        var lista = JsonSerializer.Deserialize<List<JsonElement>>(await resp.Content.ReadAsStringAsync());
        return View(lista);
    }

    [HttpPost]
    public async Task<IActionResult> Aprobar(int id)
    {
        var resp = await Api().PutAsync($"api/Solicitudes/{id}/aprobar", null);
        TempData[resp.IsSuccessStatusCode ? "Ok" : "Error"] =
            resp.IsSuccessStatusCode ? "Solicitud aprobada." : "No se pudo aprobar.";
        return RedirectToAction(nameof(Solicitudes));
    }

    [HttpPost]
    public async Task<IActionResult> Rechazar(int id)
    {
        var resp = await Api().PutAsync($"api/Solicitudes/{id}/rechazar", null);
        TempData[resp.IsSuccessStatusCode ? "Ok" : "Error"] =
            resp.IsSuccessStatusCode ? "Solicitud rechazada." : "No se pudo rechazar.";
        return RedirectToAction(nameof(Solicitudes));
    }

    // ---------- Animales ----------
    public async Task<IActionResult> Animales()
    {
        var json = await Api().GetStringAsync("api/Animales");
        return View(JsonSerializer.Deserialize<List<JsonElement>>(json));
    }

    [HttpGet]
    public IActionResult CrearAnimal() => View("AnimalForm", new AnimalFormVm());

    [HttpGet]
    public async Task<IActionResult> EditarAnimal(int id)
    {
        var resp = await Api().GetAsync($"api/Animales/{id}");
        if (!resp.IsSuccessStatusCode)
        {
            TempData["Error"] = "No se encontró el animal.";
            return RedirectToAction(nameof(Animales));
        }
        var animal = JsonSerializer.Deserialize<AnimalFormVm>(await resp.Content.ReadAsStringAsync(), Opt);
        return View("AnimalForm", animal);
    }

    [HttpPost]
    public async Task<IActionResult> GuardarAnimal(
     AnimalFormVm m, IFormFile? foto, [FromServices] IWebHostEnvironment env)
    {
        if (!ModelState.IsValid)
            return View("AnimalForm", m);

        if (foto is { Length: > 0 })
        {
            var ext = Path.GetExtension(foto.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext) || foto.Length > 3_000_000)
            {
                ViewBag.Error = "La foto debe ser JPG, PNG o WEBP de máximo 3 MB.";
                return View("AnimalForm", m);
            }

            var carpeta = Path.Combine(env.WebRootPath, "img", "animales");
            Directory.CreateDirectory(carpeta);
            var nombre = Guid.NewGuid().ToString("N") + ext;
            using (var fs = System.IO.File.Create(Path.Combine(carpeta, nombre)))
                await foto.CopyToAsync(fs);

            m.FotoUrl = "/img/animales/" + nombre;
        }

        var resp = m.IdAnimal == 0
            ? await Api().PostAsJsonAsync("api/Animales", m)
            : await Api().PutAsJsonAsync("api/Animales", m);

        if (!resp.IsSuccessStatusCode)
        {
            ViewBag.Error = "No se pudo guardar el animal.";
            return View("AnimalForm", m);
        }

        TempData["Ok"] = m.IdAnimal == 0 ? "Animal creado." : "Animal actualizado.";
        return RedirectToAction(nameof(Animales));
    }

    [HttpPost]
    public async Task<IActionResult> EliminarAnimal(int id)
    {
        var resp = await Api().DeleteAsync($"api/Animales/{id}");
        TempData[resp.IsSuccessStatusCode ? "Ok" : "Error"] =
            resp.IsSuccessStatusCode ? "Animal eliminado." : "No se pudo eliminar (¿tiene solicitudes asociadas?).";
        return RedirectToAction(nameof(Animales));
    }
}