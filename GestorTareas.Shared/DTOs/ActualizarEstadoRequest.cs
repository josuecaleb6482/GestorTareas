namespace GestorTareas.Shared.DTOs
{
    public record ActualizarEstadoRequest(Guid EstadoId, byte[] RowVersion);
}
