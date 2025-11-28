using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("actualizacion")]
    public class Actualizacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required(ErrorMessage = "No puede ir vacio")]
        [StringLength(25)]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "No puede ir vacio")]
        [StringLength(20)]
        [Column("serie")]
        public string Serie { get; set; }

        [Required(ErrorMessage = "No puede ir vacio")]
        [StringLength(100)]
        [Column("model")]
        public string Model { get; set; }

        [Required(ErrorMessage = "No puede ir vacio")]
        [StringLength(15)]
        [Column("marca")]
        public string Marca { get; set; }

        [Required]
        [Column("f_compra", TypeName = "date")]
        public DateTime FCompra { get; set; }

        [StringLength(200)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [StringLength(255)]
        [Column("facturas")]
        public string? Facturas { get; set; }

        [StringLength(55)]
        [Column("orden_compra")]
        public string? Orden_compra { get; set; }

        // Relación con Equipo
        [Required]
        [Column("equipo_id")]
        public long EquipoId { get; set; }

        [ForeignKey("EquipoId")]
        public Equipo? Equipo { get; set; }

        // Constructor por defecto
        public Actualizacion()
        {
            Nombre = string.Empty;
            Serie = string.Empty;
            Model = string.Empty;
            Marca = string.Empty;
        }

        // Constructor con parámetros
        public Actualizacion(long id, string nombre, string serie, string model,
                             string marca, DateTime fCompra, string? observaciones,
                             string? facturas, string orden_compra,long equipoId)
        {
            Id = id;
            Nombre = nombre;
            Serie = serie;
            Model = model;
            Marca = marca;
            FCompra = fCompra;
            Observaciones = observaciones;
            Facturas = facturas;
            Orden_compra = orden_compra;
            EquipoId = equipoId;
        }

        // Constructor alternativo sin ID (para crear nuevos registros)
        public Actualizacion(string nombre, string serie, string model,
                             string marca, DateTime fCompra, string? observaciones,
                             string? facturas, string orden_compra,long equipoId)
        {
            Nombre = nombre;
            Serie = serie;
            Model = model;
            Marca = marca;
            FCompra = fCompra;
            Observaciones = observaciones;
            Facturas = facturas;
            Orden_compra= orden_compra;
            EquipoId = equipoId;
        }
    }
}