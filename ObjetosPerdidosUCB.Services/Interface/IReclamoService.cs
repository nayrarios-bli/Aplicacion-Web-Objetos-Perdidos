using ObjetosPerdidosUCB.Core.Entities;
using ObjetosPerdidosUCB.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;

namespace ObjetosPerdidosUCB.Services.Interfaces
{
    public interface IReclamoService
    {
        Task<IEnumerable<Reclamo>> GetAllReclamosAsync(ReclamoQueryFilters? filters);
        Task<bool> ExistsPendienteAsync(uint idObjeto, uint idUsuario);
        Task<Reclamo?> GetReclamoByIdAsync(uint id);
        Task InsertReclamo(Reclamo objeto);
        Task DeleteReclamo(uint objeto);
        Task UpdateReclamo(uint idReclamo, string estado, string? observacion, uint idUsuarioAdmin);
        Task MarcarEntregadoAsync(uint idReclamo, uint idUsuarioAdmin);
    }
}