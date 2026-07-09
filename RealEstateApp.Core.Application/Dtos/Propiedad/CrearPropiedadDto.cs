
namespace RealEstateApp.Core.Application.Dtos.Propiedad
{
    public class CrearPropiedadDto
    {
        public string Codigo { get; set; } = null!;
        public decimal Precio { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal Tamano { get; set; }
        public int CantidadHabitaciones { get; set; }
        public int CantidadBanos { get; set; }
        public int IdTipoPropiedad { get; set; }
        public int IdTipoVenta { get; set; }
        public string IdAgente { get; set; } = null!;
    }
}
