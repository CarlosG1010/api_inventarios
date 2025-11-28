using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("dispositivo")]
    public class Dispositivo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        [Column("nom_dispositivo")]
        public string NomDispositivo { get; set; }

        [Required(ErrorMessage = "Este campo no puede ir sin estado")]
        [Column("estado_dp", TypeName = "int")] // Mapear a la columna real

        public int EstadoDp { get; set; } = 1; // valor por defecto

        // Constructor por defecto
        public Dispositivo()
        {
            EstadoDp = 1;
        }

        // Constructor con parámetros
        public Dispositivo(long id, string nomDispositivo, int estadoDp)
        {
            Id = id;
            NomDispositivo = nomDispositivo;
            EstadoDp = estadoDp;
        }
    }
}
