namespace RealEstateApp.Core.Application.Dtos
{
    public class AgenteDto
    {
        public required string Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public int CantidadPropiedades { get; set; }
        public bool Estado { get; set; }
    }
}