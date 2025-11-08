using GestorTareas.Domain.Interfaces;
using GestorTareas.Domain.Models;
using GestorTareas.Shared.Common;
using GestorTareas.Shared.DTOs;

namespace GestorTareas.Application.Services
{
    public class TareasService : ITareasService
    {
        private readonly ITareasRepository _repo;

        public TareasService(ITareasRepository repo) => _repo = repo;

        public async Task<Result<IEnumerable<Tarea>>> ListarAsync()
            => Result<IEnumerable<Tarea>>.Ok(await _repo.ListarAsync());

        public async Task<Result<Guid>> CrearAsync(CrearTareaRequest request, string usuario)
        {
            var id = Guid.CreateVersion7();
            await _repo.CrearAsync(id, request.Titulo, request.Descripcion, request.EstadoId, usuario);
            return Result<Guid>.Ok(id);
        }

        public async Task<Result> ActualizarEstadoAsync(
            Guid id, ActualizarEstadoRequest request, string usuario)
            => await _repo.ActualizarEstadoAsync(id, request.EstadoId, request.RowVersion, usuario)
                ? Result.Ok()
                : Result.Conflict("La tarea fue modificada por otro proceso.");

        public async Task<Result> EliminarAsync(Guid id, string usuario)
            => await _repo.EliminarAsync(id, usuario)
                ? Result.Ok()
                : Result.NotFound("La tarea no existe.");

        public async Task<Result<IEnumerable<TareaHistorico>>> ObtenerHistoricoAsync(Guid tareaId)
            => Result<IEnumerable<TareaHistorico>>.Ok(await _repo.ObtenerHistoricoAsync(tareaId));

        public async Task<Result<IEnumerable<Estado>>> ListarEstadosAsync()
            => Result<IEnumerable<Estado>>.Ok(await _repo.ListarEstadosAsync());
    }
}
