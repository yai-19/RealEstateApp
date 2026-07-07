using RealEstateApp.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateApp.Core.Domain.Interfaces
{
    public interface IPropiedadRepository : IGenericRepository<Propiedad>
    {
        Task<Propiedad> GetByCodigoAsync(string codigo);
        Task<List<Propiedad>> GetByAgenteIdAsync(string agenteId);
        Task<bool> ExisteCodigoAsync(string codigo);
    }
}
