namespace RealEstateApp.Core.Application.ViewModels.Account
{
    public class AgentViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string FotoUrl { get; set; } = string.Empty;
        public bool EsActivo { get; set; }
        public int CantidadPropiedades { get; set; }
    }
}
