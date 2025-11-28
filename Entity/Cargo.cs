using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api_arquitectura.Entity
{
    [Table("Cargo")]
    public class Cargo
    {
        [Key]
        [Column("Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(120)]
        [Column("name_cargo")]
        public string name_cargo { get; set; } = string.Empty;


        [JsonPropertyName("f_create")]
        [Column("f_create")]
        public DateTime? FCreate { get; set; }

        [Required(ErrorMessage = "Este campo no puede ir sin estado")]
        [Column("estado")]
        public int Estado { get; set; } = 1;

        public Cargo()
        {
            Estado = 1;
        }

        public Cargo(long id, string name_cargo, DateTime? fCreate, int estado)
        {
            Id = id;
            name_cargo = name_cargo;
            FCreate = fCreate;
            Estado = estado;
        }
    }
}