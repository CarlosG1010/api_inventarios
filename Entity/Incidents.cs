using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("incidents")]
    public class Incidents
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("titulo")]
        public string Titulo { get; set; }

        [StringLength(255)]
        [Column("detalle")]
        public string? Detalle { get; set; }

        [Required]
        [Column("fecha_incidencia", TypeName = "date")]
        public DateTime FechaIncidencia { get; set; }

        [StringLength(120)]
        [Column("document")]
        public string? Document { get; set; }

        [Required]
        [ForeignKey("Equipo")]
        [Column("equipo_id")]
        public long EquipoId { get; set; }
        public virtual Equipo Equipo { get; set; }

        [Required]
        [ForeignKey("IncidentType")]
        [Column("incident_type_id")]
        public long IncidentTypeId { get; set; }
        public virtual IncidentType IncidentType { get; set; }

        [Column("estado")]
        public int Estado { get; set; } = 1;

        // Constructor vacío
        public Incidents() { }

        // Constructor con parámetros
        public Incidents(long id, string titulo, string detalle, DateTime fechaIncidencia, string document, Equipo equipo, IncidentType incidentType)
        {
            Id = id;
            Titulo = titulo;
            Detalle = detalle;
            FechaIncidencia = fechaIncidencia;
            Document = document;
            Equipo = equipo;
            IncidentType = incidentType;
            EquipoId = equipo.Id;
            IncidentTypeId = incidentType.Id;
        }
    }
}
