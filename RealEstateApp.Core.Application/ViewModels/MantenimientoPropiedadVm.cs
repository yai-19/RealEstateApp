using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Application.ViewModels;

public class MantenimientoPropiedadVm
{
    public int Id { get; set; }
    
    public string? Codigo { get; set; }

    [Required(ErrorMessage = "El precio de la propiedad es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser un valor mayor que cero.")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "La descripción de la propiedad es requerida.")]
    [StringLength(1000, ErrorMessage = "La descripción no puede exceder los 1000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tamaño en metros de la propiedad es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El tamaño en metros debe ser un valor mayor que cero.")]
    public decimal Tamano { get; set; }

    [Required(ErrorMessage = "La cantidad de habitaciones es requerida.")]
    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de habitaciones no puede ser menor que cero.")]
    public int CantidadHabitaciones { get; set; }

    [Required(ErrorMessage = "La cantidad de baños es requerida.")]
    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de baños no puede ser menor que cero.")]
    public int CantidadBanos { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un tipo de propiedad.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de propiedad válido.")]
    public int TipoPropiedadId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un tipo de venta.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de venta válido.")]
    public int TipoVentaId { get; set; }

    public string? AgenteId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar al menos una mejora para la propiedad.")]
    public List<int> MejorasIds { get; set; } = new();

    public List<IFormFile>? ImagenesFiles { get; set; }
    public List<string>? ImagenesUrls { get; set; }
}
