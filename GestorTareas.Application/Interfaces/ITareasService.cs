using GestorTareas.Shared.DTOs;
using GestorTareas.Application.Common;
using GestorTareas.Domain.Models;

namespace GestorTareas.Application.Interfaces
{
    public interface ITareasService
    {
        Task<Result<IEnumerable<Tarea>>> ListarAsync();
        Task<Result<Guid>> CrearAsync(CrearTareaRequest request, string usuario);
        Task<Result> ActualizarEstadoAsync(Guid tareaId, ActualizarEstadoRequest request, string usuario);
        Task<Result> EliminarAsync(Guid tareaId, string usuario);
    }
}
