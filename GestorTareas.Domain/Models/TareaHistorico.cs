namespace GestorTareas.Domain.Models
{
    public class TareaHistorico
    {
        public Guid HistoricoId { get; set; }
        public Guid TareaId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public Guid EstadoId { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? Usuario { get; set; }
    }
}
