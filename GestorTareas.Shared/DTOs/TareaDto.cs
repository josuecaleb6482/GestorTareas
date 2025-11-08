namespace GestorTareas.Shared.DTOs
{
    public class TareaDto
    {
        public Guid TareaId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public Guid EstadoId { get; set; }
        public string EstadoNombre { get; set; } = string.Empty;
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
