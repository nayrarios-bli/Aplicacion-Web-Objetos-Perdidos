using ObjetosPerdidosUCB.Core.Entities;
using ObjetosPerdidosUCB.Core.Excepctions;
using ObjetosPerdidosUCB.Core.Interfaces;
using ObjetosPerdidosUCB.Core.QueryFilters;
using ObjetosPerdidosUCB.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ObjetosPerdidosUCB.Services.Service
{
    public class ReclamoService : IReclamoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioService _usuarioService;
        private readonly IObjetoService _objetoService;

        public ReclamoService(
            IUnitOfWork unitOfWork,
            IUsuarioService usuarioService,
            IObjetoService objetoService)
        {
            _unitOfWork = unitOfWork;
            _usuarioService = usuarioService;
            _objetoService = objetoService;
        }

        public async Task<IEnumerable<Reclamo>> GetAllReclamosAsync(ReclamoQueryFilters? filters)
        {
            filters ??= new ReclamoQueryFilters();
            IEnumerable<Reclamo> reclamos;
            reclamos = await _unitOfWork.ReclamoRepository.GetAllReclamosAsync();

            if (filters.FechaEmitida != null)
            {
                reclamos = reclamos.Where(x => x.FechaEmitida.ToShortDateString() ==
                    Convert.ToDateTime(filters.FechaEmitida).ToShortDateString());

            }
            if (filters.Estado != null)
            {
                reclamos = reclamos.Where(x => x.Estado == filters.Estado);
            }
            if (filters.objeto != null)
            {
                reclamos = reclamos.Where(x => x.IdObjetoNavigation.Nombre == filters.objeto);
            }
            if (filters.usuario != null)
            {
                reclamos = reclamos.Where(x => x.IdUsuarioNavigation.Nombre == filters.usuario);
            }

            return reclamos;
        }

        public async Task<bool> ExistsPendienteAsync(uint idObjeto, uint idUsuario)
        {
            return await _unitOfWork.ReclamoRepository.ExistsPendienteAsync(idObjeto, idUsuario);
        }

        public async Task<Reclamo?> GetReclamoByIdAsync(uint id)
        {
            return await _unitOfWork.ReclamoRepository.GetById(id);
        }

        public async Task InsertReclamo(Reclamo reclamo)
        {
            if (string.IsNullOrWhiteSpace(reclamo.Justificacion))
                throw new BusinessException("La justificación del reclamo es obligatoria.");

            var usuario = await _usuarioService.GetUsuarioByIdAsync(reclamo.IdUsuario);
            if (usuario == null || !usuario.Estado)
                throw new BusinessException("El usuario no existe o está inactivo.");

            var objeto = await _objetoService.GetDetalleAsync(reclamo.IdObjeto);
            if (objeto == null)
                throw new BusinessException("El objeto no existe o no está disponible.", HttpStatusCode.NotFound);

            if (await _unitOfWork.ReclamoRepository.ExistsPendienteAsync(reclamo.IdObjeto, reclamo.IdUsuario))
                throw new BusinessException("Ya tienes un reclamo pendiente para este objeto.", HttpStatusCode.Conflict);

            reclamo.Estado = "pendiente";
            reclamo.FechaEmitida = DateTime.Now;

            await _unitOfWork.ReclamoRepository.Add(reclamo);
        }

        public async Task UpdateReclamo(
    uint idReclamo,
    string estado,
    string? observacion,
    uint idUsuarioAdmin)
        {
            await _usuarioService.ValidarAdministradorAsync(idUsuarioAdmin);

            var existente =
                await _unitOfWork.ReclamoRepository.GetById(idReclamo);

            if (existente == null)
                throw new BusinessException(
                    "El reclamo no existe.",
                    HttpStatusCode.NotFound);

            if (!string.Equals(
                    existente.Estado?.Trim(),
                    "pendiente",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessException(
                    $"Solo se pueden revisar reclamos pendientes. Estado actual: '{existente.Estado}'.",
                    HttpStatusCode.Conflict);
            }

            var nuevoEstado = estado.Trim().ToLowerInvariant();

            if (nuevoEstado != "aprobado" && nuevoEstado != "rechazado")
                throw new BusinessException("El estado debe ser aprobado o rechazado.");

            if (nuevoEstado == "rechazado" &&
                string.IsNullOrWhiteSpace(observacion))
            {
                throw new BusinessException("Debes indicar el motivo del rechazo.");
            }

            existente.Estado = nuevoEstado;
            existente.Observacion = observacion;
            existente.IdRevisor = idUsuarioAdmin;
            existente.FechaRevisada = DateTime.Now;

            await _unitOfWork.ReclamoRepository.Update(existente);
        }

        public async Task MarcarEntregadoAsync(uint idReclamo, uint idUsuarioAdmin)
        {
            await _usuarioService.ValidarAdministradorAsync(idUsuarioAdmin);

            var reclamo = await _unitOfWork.ReclamoRepository.GetById(idReclamo);
            if (reclamo == null)
                throw new BusinessException("El reclamo no existe.", HttpStatusCode.NotFound);

            if (reclamo.Estado != "aprobado" || reclamo.IdRevisor == null)
                throw new BusinessException(
                    "El administrador debe verificar que el reclamante es el propietario antes de entregar el objeto.");

            var objeto = await _unitOfWork.ObjetoRepository
                   .GetObjetoParaActualizarAsync(reclamo.IdObjeto);

            if (objeto == null)
                throw new BusinessException(
                    "El objeto no existe.",
                    HttpStatusCode.NotFound);

            objeto.Estado = false;

            await _unitOfWork.ObjetoRepository.UpdateObjetoAsync(objeto);
        }
        public async Task DeleteReclamo(uint id)
        {
            await _unitOfWork.ReclamoRepository.Delete(id);
        }

       
    }
}
