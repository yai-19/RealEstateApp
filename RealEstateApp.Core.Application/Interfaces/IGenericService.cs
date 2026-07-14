
namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IGenericService<T> where T : class
    {
        Task<IEnumerable<TDto>> ObtenerTodosAsync<TDto>() where TDto : class;
        Task<TDto?> ObtenerPorIdAsync<TDto>(int id) where TDto : class;
        Task<(bool Exito, string Mensaje, int? Id)> CrearAsync<TCreateDto>(TCreateDto dto) where TCreateDto : class;
        Task<(bool Exito, string Mensaje)> ActualizarAsync<TUpdateDto>(int id, TUpdateDto dto) where TUpdateDto : class;
        Task<(bool Exito, string Mensaje)> EliminarAsync(int id);
    }
}
