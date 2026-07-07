using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Domain.Entities;

public class ImagenPropiedad
{
    public int Id { get; set; }

    public  required string Url { get; set; }

    public int PropiedadId { get; set; }
    public Propiedad? Propiedad { get; set; }
}
