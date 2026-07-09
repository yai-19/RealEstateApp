
namespace RealEstateApp.Core.Application.Dtos.Propiedad
{
    public class RespuestaPropiedadDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = null!;
        public decimal Precio { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal Tamano { get; set; }
        public int CantidadHabitaciones { get; set; }
        public int CantidadBanos { get; set; }
        public string Estado { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
        public string IdAgente { get; set; } = null!;
        public int IdTipoPropiedad { get; set; }
        public string NombreTipoPropiedad { get; set; } = null!;
        public int IdTipoVenta { get; set; }
        public string NombreTipoVenta { get; set; } = null!;
        public List<RespuestaImagenPropiedadDto> Imagenes { get; set; } = new();
        public List<RespuestaMejoraDto> Mejoras { get; set; } = new();
    }
    public class RespuestaImagenPropiedadDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = null!;
    }

    public class RespuestaMejoraDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
    }
}
