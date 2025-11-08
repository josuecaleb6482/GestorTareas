using GestorTareas.Domain.Models;

namespace GestorTareas.Domain.Interfaces
{
    public interface ITareasRepository
    {
        Task<IEnumerable<Tarea>> ListarAsync();
        Task CrearAsync(Guid id, string titulo, string descripcion, Guid estadoId, string usuario);
        Task<bool> ActualizarEstadoAsync(Guid id, Guid estadoId, byte[] rowVersion, string usuario);
        Task<bool> EliminarAsync(Guid id, string usuario);
        Task<IEnumerable<TareaHistorico>> ObtenerHistoricoAsync(Guid tareaId);
        Task<IEnumerable<Estado>> ListarEstadosAsync();
    }
}
