using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("asignacion")]
    public class Asignacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]  // Mapear explícitamente
        public long Id { get; set; }

        [Required]
        [StringLength(18)]
        [Column("code_asigned")]  // Mapear a la columna real de tu BD
        public string CodeAsigned { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("observaciones")]  // Mapear a la columna real de tu BD
        public string? Observaciones { get; set; }

        [Required]
        [Column("f_prestamo", TypeName = "date")]  // Mapear a la columna real de tu BD
        public DateTime FPrestamo { get; set; }

        [Column("f_devolucion", TypeName = "date")]  // Mapear a la columna real de tu BD
        public DateTime? FDevolucion { get; set; }

        [StringLength(90)]
        [Column("ubicacion")]  // Mapear a la columna real de tu BD
        public string? Ubicacion { get; set; }

        [Required(ErrorMessage = "Este campo no puede ir sin estado")]
        [Column("st_prestamo", TypeName = "int")]  // Mapear a la columna real de tu BD
        public int StPrestamo { get; set; } = 1;

        // Foreign Keys - Mapear a las columnas reales de tu BD
        [Required]
        [Column("equipo_id")]  // Mapear a la columna real de tu BD
        [ForeignKey("Equipo")]
        public long EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        [Required]
        [Column("usuario_id")]  // Mapear a la columna real de tu BD
        [ForeignKey("Usuario")]
        public long UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        // Constructor por defecto
        public Asignacion()
        {
            StPrestamo = 1;
            CodeAsigned = string.Empty;
        }

        // Constructor con parámetros
        public Asignacion(long id, string codeAsigned, string? observaciones, DateTime fPrestamo,
                          DateTime? fDevolucion, string? ubicacion, int stPrestamo,
                          long equipoId, long usuarioId)
        {
            Id = id;
            CodeAsigned = codeAsigned;
            Observaciones = observaciones;
            FPrestamo = fPrestamo;
            FDevolucion = fDevolucion;
            Ubicacion = ubicacion;
            StPrestamo = stPrestamo;
            EquipoId = equipoId;
            UsuarioId = usuarioId;
        }
    }
}