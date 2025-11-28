using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("marcas")]
    public class Marcas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required(ErrorMessage = "Este campo no puede ir vacio")]
        [Column("name_marca")]
        [StringLength(25)]
        public string NameMarca { get; set; }

        [Required(ErrorMessage = "Este campo no puede ir sin estado")]
        [Column("estado", TypeName = "int")]
        public int Estado { get; set; } = 1;  // valor por defecto

        // Constructor por defecto
        public Marcas()
        {
            Estado = 1;
        }

        // Constructor con parámetros
        public Marcas(long id, string nameMarca, int estado)
        {
            Id = id;
            NameMarca = nameMarca;
            Estado = estado;
        }
    }
}
