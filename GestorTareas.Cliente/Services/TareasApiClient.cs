using GestorTareas.Domain.Models;
using GestorTareas.Shared.DTOs;

namespace GestorTareas.Cliente.Services
{
    public class TareasApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TareasApiClient> _logger;

        public TareasApiClient(HttpClient httpClient, ILogger<TareasApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IEnumerable<Tarea>?> ListarAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo listar de tareas");
                var tareas = await _httpClient.GetFromJsonAsync<IEnumerable<Tarea>>("api/tareas");

                _logger.LogInformation("Se obtuvieron {Count} tareas", tareas?.Count() ?? 0);
                return tareas;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de tareas");
                throw;
            }
        }

        public async Task<IEnumerable<Estado>?> ListarEstadosAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de estados");
                var estados = await _httpClient.GetFromJsonAsync<IEnumerable<Estado>>("api/tareas/estados");

                _logger.LogInformation("Se obtuvieron {Count} estados", estados?.Count() ?? 0);
                return estados;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de estados");
                throw;
            }
        }

        public async Task<Guid?> CrearAsync(CrearTareaRequest request)
        {
            try
            {
                _logger.LogInformation("Creando nueva tarea: {Titulo}", request.Titulo);
                var response = await _httpClient.PostAsJsonAsync("api/tareas", request);

                if (response.IsSuccessStatusCode)
                {
                    var id = await response.Content.ReadFromJsonAsync<Guid>();

                    _logger.LogInformation("Tarea creada exitosamente con ID: {TareaId}", id);
                    return id;
                }

                _logger.LogWarning("Error al crear tarea. Status: {StatusCode}", response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción al crear tarea");
                throw;
            }
        }

        public async Task<bool> ActualizarEstadoAsync(Guid tareaId, ActualizarEstadoRequest request)
        {
            try
            {
                _logger.LogInformation("Actualizando estado de tarea {TareaId} a estado {EstadoId}", tareaId, request.EstadoId);
                var response = await _httpClient.PutAsJsonAsync($"api/tareas/{tareaId}/estado", request);

                var success = response.IsSuccessStatusCode;
                if (success)
                {
                    _logger.LogInformation("Estado actualizado exitosamente para tarea {TareaId}", tareaId);
                }
                else
                {
                    _logger.LogWarning("Error al actualizar estado. Status: {StatusCode}", response.StatusCode);
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción al actualizar estado de tarea {TareaId}", tareaId);
                throw;
            }
        }

        public async Task<bool> EliminarAsync(Guid tareaId)
        {
            try
            {
                _logger.LogInformation("Eliminando tarea {TareaId}", tareaId);
                var response = await _httpClient.DeleteAsync($"api/tareas/{tareaId}");

                _logger.LogInformation("DELETE response status: {StatusCode} para tarea {TareaId}", response.StatusCode, tareaId);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("Tarea {TareaId} no encontrada (404)", tareaId);
                    return false;
                }

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Tarea {TareaId} eliminada exitosamente", tareaId);
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción al eliminar tarea {TareaId}", tareaId);
                throw;
            }
        }

        public async Task<IEnumerable<TareaHistorico>?> ObtenerHistoricoAsync(Guid tareaId)
        {
            try
            {
                _logger.LogInformation("Obteniendo historial de tarea {TareaId}", tareaId);
                var historico = await _httpClient.GetFromJsonAsync<IEnumerable<TareaHistorico>>($"api/tareas/{tareaId}/historico");
               
                _logger.LogInformation("Se obtuvieron {Count} registros históricos para tarea {TareaId}", historico?.Count() ?? 0, tareaId);
                return historico;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener historial de tarea {TareaId}", tareaId);
                return null;
            }
        }
    }
}
