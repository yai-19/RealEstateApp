namespace RealEstateApp.Core.Domain.Entities;

public class Mensaje
{
    public int Id { get; set; }
    public required string Contenido { get; set; }
    public DateTime Fecha { get; set; }

    public required string RemitenteId { get; set; }
    public required string DestinatarioId { get; set; }
    public int PropiedadId { get; set; }

    public Propiedad? Propiedad { get; set; }
 
}
