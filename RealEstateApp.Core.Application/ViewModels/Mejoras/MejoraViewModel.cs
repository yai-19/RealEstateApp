namespace RealEstateApp.Core.Application.ViewModels.Mejoras
{
    public class MejoraViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public int CantidadPropiedades { get; set; }
    }
}
