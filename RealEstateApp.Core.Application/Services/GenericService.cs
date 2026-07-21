using AutoMapper;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Interfaces;

namespace RealEstateApp.Core.Application.Services
{

    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> _repository;
        protected readonly IMapper _mapper;

        public GenericService(IGenericRepository<T> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TDto>> ObtenerTodosAsync<TDto>() where TDto : class
        {
            try
            {
                var entidades = await _repository.GetAllAsync();
                return _mapper.Map<IEnumerable<TDto>>(entidades);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener registros: {ex.Message}");
            }
        }

        public async Task<TDto?> ObtenerPorIdAsync<TDto>(int id) where TDto : class
        {
            try
            {
                var entidad = await _repository.GetByIdAsync(id);
                return entidad == null ? null : _mapper.Map<TDto>(entidad);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener registro: {ex.Message}");
            }
        }

        public async Task<(bool Exito, string Mensaje, int? Id)> CrearAsync<TCreateDto>(TCreateDto dto) where TCreateDto : class
        {
            try
            {
                var entidad = _mapper.Map<T>(dto);
                var entityCreated = await _repository.AddAsync(entidad);

                var idProperty = typeof(T).GetProperty("Id");
                int? id = idProperty != null ? (int?)idProperty.GetValue(entityCreated) : null;

                return (true, "Registro creado exitosamente", id);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return (false, $"Error al crear: {msg}", null);
            }
        }


        public async Task<(bool Exito, string Mensaje)> ActualizarAsync<TUpdateDto>(int id, TUpdateDto dto) where TUpdateDto : class
        {
            try
            {
                var entidad = await _repository.GetByIdAsync(id);
                if (entidad == null)
                    return (false, "Registro no encontrado");

                _mapper.Map(dto, entidad);
                await _repository.UpdateAsync(entidad);
                return (true, "Registro actualizado exitosamente");
            }
            catch (Exception ex)
            {
                return (false, $"Error al actualizar: {ex.Message}");
            }
        }

        public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _repository.GetByIdAsync(id);
                if (entidad == null)
                    return (false, "Registro no encontrado");

                await _repository.DeleteAsync(entidad);
                return (true, "Registro eliminado exitosamente");
            }
            catch (Exception ex)
            {
                return (false, $"Error al eliminar: {ex.Message}");
            }
        }
    }
}