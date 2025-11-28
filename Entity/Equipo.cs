using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("equipo")]
    public class Equipo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        
        [StringLength(15)]
        [Column("hostname")]
        public string? Hostname { get; set; }

        [StringLength(15)]
        [Column("serie")]
        public string? Serie { get; set; }

        [StringLength(100)]
        [Column("modelo")]
        public string? Modelo { get; set; }

        [Required]
        [StringLength(15)]
        [Column("tipo_adquisicion")]
        public string TipoAdquisicion { get; set; }

        [Column("fecha_compra", TypeName = "date")]
        public DateTime? FechaCompra { get; set; }

        [StringLength(25)]
        [Column("procesador")]
        public string? Procesador { get; set; }

        [StringLength(25)]
        [Column("memoria")]
        public string? Memoria { get; set; }

        [StringLength(25)]
        [Column("disco")]
        public string? Disco { get; set; }

        [StringLength(255)]
        [Column("ficha_activo")]
        public string? FichaActivo { get; set; }

        [StringLength(255)]
        [Column("facturas")]
        public string? Facturas { get; set; }

        [StringLength(55)]
        [Column("orden_compra")]
        public string? Orden_compra { get; set; }

        [Required]
        [Column("estado")]
        public int Estado { get; set; } = 2;

        // Foreign Keys
        [Required]
        [Column("empresa_id")]
        public long EmpresaId { get; set; }

        [ForeignKey("EmpresaId")]
        public Empresa? Empresa { get; set; }

        [Required]
        [Column("dispositivo_id")]
        public long DispositivoId { get; set; }

        [ForeignKey("DispositivoId")]
        public Dispositivo? Dispositivo { get; set; }

        [Required]
        [Column("marcas_id")]
        public long MarcasId { get; set; }

        [ForeignKey("MarcasId")]
        public Marcas? Marcas { get; set; }

        // Constructor por defecto
        public Equipo()
        {
            Hostname = string.Empty;
            Serie = string.Empty;
            Modelo = string.Empty;
            TipoAdquisicion = string.Empty;
            Estado = 2;
        }

        // Constructor con parámetros
        public Equipo(long id, string hostname, string serie, string modelo,
                      string tipoAdquisicion, DateTime fechaCompra, string? procesador,
                      string? memoria, string? disco, string? fichaActivo, string? facturas,string orden_compra,
                      int estado, long empresaId, long dispositivoId, long marcasId)
        {
            Id = id;
            Hostname = hostname;
            Serie = serie;
            Modelo = modelo;
            TipoAdquisicion = tipoAdquisicion;
            FechaCompra = fechaCompra;
            Procesador = procesador;
            Memoria = memoria;
            Disco = disco;
            FichaActivo = fichaActivo;
            Facturas = facturas;
            Orden_compra = orden_compra;
            Estado = estado;
            EmpresaId = empresaId;
            DispositivoId = dispositivoId;
            MarcasId = marcasId;
        }
    }
}