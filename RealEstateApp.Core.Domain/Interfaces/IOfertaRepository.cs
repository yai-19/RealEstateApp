using RealEstateApp.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateApp.Core.Domain.Interfaces
{
    public interface IOfertaRepository : IGenericRepository<Oferta>
    {
        Task<List<Oferta>> GetByPropiedadIdAsync(int propiedadId);
        Task<List<Oferta>> GetPendientesByPropiedadIdAsync(int propiedadId);
    }
}
