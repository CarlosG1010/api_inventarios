using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("incident_type")]
    public class IncidentType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        [Column("name_incidents")]
        public string NameIncidents { get; set; }

        [Required]
        [Column("status", TypeName = "int")]
        public int Status { get; set; } = 1; // valor por defecto

        // Constructor por defecto
        public IncidentType()
        {
            Status = 1;
        }

        // Constructor con parámetros
        public IncidentType(long id, string nameIncidents, int status)
        {
            Id = id;
            NameIncidents = nameIncidents;
            Status = status;
        }
    }
}
