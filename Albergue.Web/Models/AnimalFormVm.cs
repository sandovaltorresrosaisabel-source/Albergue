using System.ComponentModel.DataAnnotations;

namespace Albergue.Web.Models;

public class AnimalFormVm
{
    public int IdAnimal { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La especie es obligatoria.")]
    public string Especie { get; set; } = "";

    [Range(0, 40, ErrorMessage = "La edad debe estar entre 0 y 40.")]
    public int? Edad { get; set; }

    [Required]
    public string Estado { get; set; } = "Disponible";

    public DateOnly FechaIngreso { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? FotoUrl { get; set; }
}