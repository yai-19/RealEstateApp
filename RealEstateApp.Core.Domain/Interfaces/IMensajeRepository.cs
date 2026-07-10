using RealEstateApp.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateApp.Core.Domain.Interfaces
{
    public interface IMensajeRepository : IGenericRepository<Mensaje>
    {
        Task<List<Mensaje>> GetByPropiedadYClienteAsync(int propiedadId, string clienteId);
        Task<List<string>> GetClientesConversacionAsync(int propiedadId);
    }
}
