namespace RealEstateApp.Core.Domain.Entities;

public class Mejora
{
    public int id { get; set; } 
    public required string Nombre { get; set; }

    public required string Descripcion { get; set; }    


    //nav pen a descomentar
    //public ICollection<PropiedadMejora> PropiedadMejoras { get; set; } = new List<PropiedadMejora>();
}
