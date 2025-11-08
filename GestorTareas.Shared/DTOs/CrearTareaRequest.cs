namespace GestorTareas.Shared.DTOs
{
    public record CrearTareaRequest(string Titulo, string Descripcion, Guid EstadoId);
}
