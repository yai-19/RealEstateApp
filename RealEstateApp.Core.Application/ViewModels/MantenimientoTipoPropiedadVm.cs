using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Application.ViewModels;

public class MantenimientoTipoPropiedadVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del tipo de propiedad es requerido.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es requerida.")]
    public string Descripcion { get; set; } = string.Empty;
    public int CantidadPropiedadesAsociadas { get; set; }
}
