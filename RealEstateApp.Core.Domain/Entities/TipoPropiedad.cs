
using System.Collections.Generic;


namespace RealEstateApp.Core.Domain.Entities
{
    public class TipoPropiedad
    {
        public int Id { get; set; }
        public  required string Nombre { get; set; }
        public required string Descripcion { get; set; }

        //navegacion
        public ICollection<Propiedad> Propiedades { get; set; } = new List<Propiedad>();
    }
}