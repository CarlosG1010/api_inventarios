namespace Api_arquitectura.DTO
{
    public class IncidentCreateDto
    {
        public string Titulo { get; set; }
        public string? Detalle { get; set; }
        public DateTime FechaIncidencia { get; set; }
        public long EquipoId { get; set; }
        public long IncidentTypeId { get; set; }
        public IFormFile? File { get; set; }   // PDF opcional
    }

    public class IncidentUpdateDto
    {
        public string Titulo { get; set; }
        public string? Detalle { get; set; }
        public DateTime FechaIncidencia { get; set; }
        public long EquipoId { get; set; }
        public long IncidentTypeId { get; set; }
        public IFormFile? File { get; set; }   // puede reemplazar al existente
        public bool EliminarAdjunto { get; set; } // true = borrar adjunto
    }
}
