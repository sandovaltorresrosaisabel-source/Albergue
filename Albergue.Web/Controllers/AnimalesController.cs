using System.Text.Json;
using Albergue.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Albergue.Web.Controllers;

public class AnimalesController : Controller
{
    private readonly IHttpClientFactory _factory;
    public AnimalesController(IHttpClientFactory factory) => _factory = factory;

    public async Task<IActionResult> Index(string? q, string? especie, string? estado)
    {
        var client = _factory.CreateClient("api");
        var json = await client.GetStringAsync("api/Animales");
        var lista = JsonSerializer.Deserialize<List<AnimalCardVm>>(
            json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        if (!string.IsNullOrWhiteSpace(q))
            lista = lista.Where(a => a.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(especie))
            lista = lista.Where(a => a.Especie == especie).ToList();
        if (!string.IsNullOrWhiteSpace(estado))
            lista = lista.Where(a => a.Estado == estado).ToList();

        ViewBag.Q = q;
        ViewBag.Especie = especie;
        ViewBag.Estado = estado;
        return View(lista);
    }
}