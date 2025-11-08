using Dapper;
using GestorTareas.Domain.Interfaces;
using GestorTareas.Domain.Models;
using GestorTareas.Infrastructure.Database;
using System.Data;

namespace GestorTareas.Infrastructure.Repositories
{
    public class TareasRepository : ITareasRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public TareasRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Tarea>> ListarAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<Tarea>(
                "sp_Tareas_Listar", commandType: CommandType.StoredProcedure
            );
        }

        public async Task CrearAsync(Guid id, string titulo, string descripcion, Guid estadoId, string usuario)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                "sp_Tareas_Crear",
                new { TareaId = id, Titulo = titulo, Descripcion = descripcion, EstadoId = estadoId, Usuario = usuario },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> ActualizarEstadoAsync(Guid id, Guid estadoId, byte[] rowVersion, string usuario)
        {
            using var connection = _connectionFactory.CreateConnection();
            try
            {
                await connection.ExecuteAsync(
                    "sp_Tareas_ActualizarEstado",
                    new { TareaId = id, EstadoId = estadoId, RowVersion = rowVersion, Usuario = usuario },
                    commandType: CommandType.StoredProcedure
                );
                return true;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 50000)
            {
                return false;
            }
        }

        public async Task<bool> EliminarAsync(Guid id, string usuario)
        {
            using var connection = _connectionFactory.CreateConnection();

            var existe = await connection.ExecuteScalarAsync<bool>("sp_Tareas_ExisteActiva",
                new { TareaId = id }, commandType: CommandType.StoredProcedure
            );

            if (!existe)
                return false;

            await connection.ExecuteAsync("sp_Tareas_Eliminar", new { TareaId = id, Usuario = usuario },
                commandType: CommandType.StoredProcedure
            );

            return true;
        }

        public async Task<IEnumerable<TareaHistorico>> ObtenerHistoricoAsync(Guid tareaId)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<TareaHistorico>("sp_Tareas_Historico",
                new { TareaId = tareaId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Estado>> ListarEstadosAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<Estado>("sp_Estados_Listar",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
