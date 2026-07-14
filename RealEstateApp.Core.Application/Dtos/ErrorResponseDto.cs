
namespace RealEstateApp.Core.Application.Dtos
{
    public class ErrorResponseDto
    {
        public string Mensaje { get; set; } = string.Empty;
        public List<string> Detalles { get; set; }= new List<string>();
    }
}
