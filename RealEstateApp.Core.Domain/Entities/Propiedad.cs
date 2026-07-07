using RealEstateApp.Core.Domain.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Domain.Entities;

public class Propiedad
{
    public int Id { get; set; }
    public required string Codigo { get; set; }
    public decimal Precio { get; set; }
    public required string Descripcion { get; set; }
    public decimal Tamano { get; set; }
    public int CantidadHabitaciones { get; set; }
    public int CantidadBanos { get; set; }
    public EstadoPropiedad Estado { get; set; }
    public DateTime FechaCreacion { get; set; }

    public required string AgenteId { get; set; }
    public int TipoPropiedadId { get; set; }
    public TipoPropiedad? TipoPropiedad { get; set; }

    public int TipoVentaId { get; set; }
    public TipoVenta? TipoVenta { get; set; }


    //nav
    public ICollection<ImagenPropiedad> ImagenesPropiedades { get; set; } = new List<ImagenPropiedad>();
    public ICollection<PropiedadMejora> PropiedadMejoras { get; set; } = new List<PropiedadMejora>();
    public ICollection<Oferta> Ofertas { get; set; } = new List<Oferta>();
    public ICollection<Mensaje> Mensajes { get; set; } = new List<Mensaje>();

}
