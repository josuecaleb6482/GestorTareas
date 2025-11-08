using GestorTareas.Shared.DTOs;
using GestorTareas.Shared.Common;
using GestorTareas.Domain.Models;

namespace GestorTareas.Domain.Interfaces
{
    public interface ITareasService
    {
        Task<Result<IEnumerable<Tarea>>> ListarAsync();
        Task<Result<Guid>> CrearAsync(CrearTareaRequest request, string usuario);
        Task<Result> ActualizarEstadoAsync(Guid tareaId, ActualizarEstadoRequest request, string usuario);
        Task<Result> EliminarAsync(Guid tareaId, string usuario);
        Task<Result<IEnumerable<TareaHistorico>>> ObtenerHistoricoAsync(Guid tareaId);
        Task<Result<IEnumerable<Estado>>> ListarEstadosAsync();
    }
}
