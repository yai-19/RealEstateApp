using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Application.ViewModels.Mejoras
{
    public class SaveMejoraViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la mejora es requerido.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción de la mejora es requerida.")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
