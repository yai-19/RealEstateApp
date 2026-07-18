namespace RealEstateApp.Core.Domain.Entities;

public class TipoVenta
{
    public int Id { get; set; } 
    public required string Nombre { get; set; } 
    public required string Descripcion { get; set; }

    //nav
    public ICollection<Propiedad> Propiedades { get; set; } = new List<Propiedad>();

}
