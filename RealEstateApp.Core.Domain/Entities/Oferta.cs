using RealEstateApp.Core.Domain.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Domain.Entities
{
    public class Oferta
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public EstadoOferta Estado { get; set; }
   
        public required string ClienteId { get; set; }
        public int PropiedadId { get; set; }
        public Propiedad? Propiedad { get; set; }
    }
}
