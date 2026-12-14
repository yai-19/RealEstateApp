namespace RealEstateApp.Core.Application.Dtos.Cuenta;

public class RespuestaUsuarioDto
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string FotoUrl { get; set; } = string.Empty;
    public bool EstaActivo { get; set; }
}
