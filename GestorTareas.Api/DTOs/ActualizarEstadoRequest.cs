namespace GestorTareas.Api.DTOs
{
    public record ActualizarEstadoRequest(Guid EstadoId, byte[] RowVersion);
}
