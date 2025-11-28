using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("empresa")]
public class Empresa
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")] // Mapear a la columna real
    public long Id { get; set; }

    [Required(ErrorMessage = "No puede ir vacio")]
    [StringLength(25)]
    [Column("nom_empresa")] // Mapear a la columna real
    public string NomEmpresa { get; set; }

    [Required(ErrorMessage = "No puede ir vacio")]
    [StringLength(100)]
    [Column("direccion")] // Mapear a la columna real
    public string Direccion { get; set; }

    [Required(ErrorMessage = "Este campo no puede ir sin estado")]
    [Column("st_empresa", TypeName = "int")] // Mapear a la columna real
    public int StEmpresa { get; set; } = 1;

    // Constructor por defecto
    public Empresa()
    {
        StEmpresa = 1;
    }

    // Constructor con parámetros
    public Empresa(long id, string nomEmpresa, string direccion, int stEmpresa)
    {
        Id = id;
        NomEmpresa = nomEmpresa;
        Direccion = direccion;
        StEmpresa = stEmpresa;
    }
}
