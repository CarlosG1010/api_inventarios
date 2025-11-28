namespace Api_arquitectura.Data.Dto
{
    // DTO para LECTURA (GET)
    public class AsignacionDTO
    {
        public long Id { get; set; }
        public string CodeAsigned { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public DateTime FPrestamo { get; set; }
        public DateTime? FDevolucion { get; set; }
        public string? Ubicacion { get; set; }
        public int StPrestamo { get; set; }
        public string EstadoPrestamo { get; set; } = string.Empty;
        public EquipoAsignacionDTO Equipo { get; set; } = new EquipoAsignacionDTO();
    }

    // DTO para CREAR una nueva asignación (POST)
    public class CreateAsignacionDTO
    {
        public string CodeAsigned { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public DateTime FPrestamo { get; set; }
        public string? Ubicacion { get; set; }
        public int StPrestamo { get; set; }
        public long EquipoId { get; set; }
        public long UsuarioId { get; set; }
    }

    // DTO para ACTUALIZAR una asignación existente (PUT)
    public class UpdateAsignacionDTO
    {
        public string CodeAsigned { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public DateTime FPrestamo { get; set; }
        public string? Ubicacion { get; set; }
        public int StPrestamo { get; set; }
        public long EquipoId { get; set; }
        public long UsuarioId { get; set; }
    }

    public class EquipoAsignacionDTO
    {
        public long Id { get; set; }
        public string Hostname { get; set; } = string.Empty;
        public string Serie { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string TipoAdquisicion { get; set; } = string.Empty;
        public DateTime? FechaCompra { get; set; }
        public string? Procesador { get; set; }
        public string? Memoria { get; set; }
        public string? Disco { get; set; }
        public string? FichaActivo { get; set; }
        public string NombreMarca { get; set; } = string.Empty;
        public string NombreDispositivo { get; set; } = string.Empty;
    }

    public class AsignacionesUsuarioResponseDTO
    {
        public long UsuarioId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public int TotalAsignaciones { get; set; }
        public int AsignacionesActivas { get; set; }
        public int AsignacionesDevueltas { get; set; }
        public List<AsignacionDTO> Asignaciones { get; set; } = new List<AsignacionDTO>();
    }
}