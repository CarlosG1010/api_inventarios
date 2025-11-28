using System.ComponentModel.DataAnnotations;

namespace Api_arquitectura.Data.Dto
{

    // DTO para respuestas (GET) - usado en Service
    public class EquipoResponseDto
    {
        public long Id { get; set; }

        public string? Hostname { get; set; }
        public string? Serie { get; set; }
        public string? Modelo { get; set; }
        public string TipoAdquisicion { get; set; } = string.Empty;
        public DateTime? FechaCompra { get; set; }
        public string? Procesador { get; set; }
        public string? Memoria { get; set; }
        public string? Disco { get; set; }
        public string? FichaActivo { get; set; }
        public string? Facturas { get; set; }
        public string? Orden_compra { get; set; }
        public int Estado { get; set; }

        // Relaciones
        public long EmpresaId { get; set; }
        public string EmpresaNombre { get; set; } = string.Empty;

        public long DispositivoId { get; set; }
        public string DispositivoNombre { get; set; } = string.Empty;

        public long MarcasId { get; set; }
        public string MarcasNombre { get; set; } = string.Empty;

        // Nuevos campos para asignación vigente y usuario
        public long AsignacionId { get; set; }
        public long UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public long UsuarioEmpresaId { get; set; }
        public string UsuarioEmpresaNombre { get; set; } = string.Empty;
    }

    // DTO para crear equipos (POST) - usado en Controller
    public class EquipoDTO
    {
        [Required]
        [StringLength(20)]
        public string Hostname { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Serie { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Modelo { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string TipoAdquisicion { get; set; } = string.Empty;

        public DateTime? FechaCompra { get; set; }

        [StringLength(50)]
        public string? Procesador { get; set; }

        [StringLength(25)]
        public string? Memoria { get; set; }

        [StringLength(25)]
        public string? Disco { get; set; }

        [StringLength(255)]
        public string? FichaActivo { get; set; }

        [StringLength(255)]
        public string? Facturas { get; set; }

        [StringLength(55)]
        public string? Orden_compra { get; set; }

        public int Estado { get; set; } = 1;

        // Relaciones NOT NULL
        [Required]
        public long EmpresaId { get; set; }

        [Required]
        public long DispositivoId { get; set; }

        [Required]
        public long MarcasId { get; set; }
    }

    // DTO para actualizaciones (PUT)
    public class UpdateEquipoDto
    {
        [Required]
        [StringLength(20)]
        public string Hostname { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Serie { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Modelo { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string TipoAdquisicion { get; set; } = string.Empty;

        public DateTime? FechaCompra { get; set; }

        [StringLength(50)]
        public string? Procesador { get; set; }

        [StringLength(25)]
        public string? Memoria { get; set; }

        [StringLength(25)]
        public string? Disco { get; set; }

        [StringLength(255)]
        public string? FichaActivo { get; set; }

        [StringLength(255)]
        public string? Facturas { get; set; }

        [StringLength(55)]
        public string? Orden_compra { get; set; }

        public int Estado { get; set; }

        // Relaciones
        [Required]
        public long EmpresaId { get; set; }

        [Required]
        public long DispositivoId { get; set; }

        [Required]
        public long MarcasId { get; set; }
    }

    // ======================== NUEVO DTO PARA AUTOCOMPLETADO ========================
    // DTO para autocompletado de equipos
    public class EquipoAutocompleteDto
    {
        public long Id { get; set; }
        public string? Serie { get; set; }
        public string? Hostname { get; set; }
        public string? Modelo { get; set; }
        public string DisplayText { get; set; } = string.Empty;
    }

    public class EquiposPaginadosResponseDto
    {
        public IEnumerable<EquipoResponseDto> Equipos { get; set; } = new List<EquipoResponseDto>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
    }

    // DTO para obtener información completa del equipo con asignación vigente
    public class EquipoDetalleCompletoDto
    {
        // Información del Equipo
        public long EquipoId { get; set; }
        public string? Hostname { get; set; }
        public string? Serie { get; set; }
        public string? Modelo { get; set; }
        public string TipoAdquisicion { get; set; } = string.Empty;
        public DateTime? FechaCompra { get; set; }
        public string? Procesador { get; set; }
        public string? Memoria { get; set; }
        public string? Disco { get; set; }
        public string? FichaActivo { get; set; }
        public string? Facturas { get; set; }
        public string? Orden_compra { get; set; }
        public int EstadoEquipo { get; set; }

        // Empresa del equipo
        public long EmpresaId { get; set; }
        public string EmpresaNombre { get; set; } = string.Empty;
        public string? EmpresaDireccion { get; set; }

        // Dispositivo
        public long DispositivoId { get; set; }
        public string DispositivoNombre { get; set; } = string.Empty;

        // Marca
        public long MarcaId { get; set; }
        public string MarcaNombre { get; set; } = string.Empty;

        // Asignación
        public long? AsignacionId { get; set; }
        public string? CodigoAsignacion { get; set; }
        public DateTime? FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Ubicacion { get; set; }
        public string? ObservacionesAsignacion { get; set; }
        public int? EstadoAsignacion { get; set; }

        // Usuario
        public long? UsuarioId { get; set; }
        public string? UsuarioNombres { get; set; }
        public string? UsuarioApellidos { get; set; }
        public string? UsuarioCorreo { get; set; }
        public string? UsuarioNombreCompleto { get; set; }

        // Empresa del usuario
        public long? UsuarioEmpresaId { get; set; }
        public string? UsuarioEmpresaNombre { get; set; }

        // Cargo
        public long? CargoId { get; set; }
        public string? CargoNombre { get; set; }

        public bool TieneAsignacionVigente { get; set; }
    }
}