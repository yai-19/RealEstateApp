namespace RealEstateApp.Core.Domain.Entities;

public class PropiedadFavorita
{
    public int id { get; set; }
    public required string ClienteId { get; set; }  
    public int PropiedadId { get; set; }    
    
    public Propiedad? Propiedad { get; set; }   
}
