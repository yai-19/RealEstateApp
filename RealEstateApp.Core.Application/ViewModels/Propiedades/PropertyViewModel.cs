namespace RealEstateApp.Core.Application.ViewModels.Propiedades
{
    public class PropertyViewModel
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string TipoPropiedad { get; set; } = string.Empty;
        public string TipoVenta { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Habitaciones { get; set; }
        public int Banos { get; set; }
        public decimal Tamano { get; set; }
        public string ImagenPrincipal { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string AgenteId { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public List<string> Mejoras { get; set; } = new();
        public List<string> Imagenes { get; set; } = new();
    }

    public class PropertyFilterViewModel
    {
        public string? Codigo { get; set; }
        public int? TipoPropiedadId { get; set; }
        public decimal? PrecioMinimo { get; set; }
        public decimal? PrecioMaximo { get; set; }
        public int? Habitaciones { get; set; }
        public int? Banos { get; set; }
    }
}
