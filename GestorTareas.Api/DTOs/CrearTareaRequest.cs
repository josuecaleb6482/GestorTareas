namespace GestorTareas.Api.DTOs
{
    public record CrearTareaRequest(string Titulo, string Descripcion, Guid EstadoId);
}
