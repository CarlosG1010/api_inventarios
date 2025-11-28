using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_arquitectura.Entity
{
    [Table("usuario")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")] // Mapear explícitamente a la columna de la BD
        public long Id { get; set; }

        [Required(ErrorMessage = "Name cannot be null")]
        [StringLength(40)]
        [Column("nombres")] // Mapear a la columna de la BD
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name cannot be null")]
        [StringLength(40)]
        [Column("apellidos")] // Mapear a la columna de la BD
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Ingrese un correo valido")]
        [StringLength(40)]
        [Column("correo")] // Mapear a la columna de la BD
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Column("contraseña")] // Mapear a la columna de la BD
        public string Contraseña { get; set; } = string.Empty;

        [Required(ErrorMessage = "Este campo no puede ir sin estado")]
        [Column("estado", TypeName = "int")] // Mapear a la columna de la BD
        public int Estado { get; set; } = 1;

        // Relación con Empresa
        [Required]
        [Column("empresa_id")] // CORREGIDO: Mapear a la columna real
        [ForeignKey("empresa_id")]
        public long EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }

        // Relación opcional con Cargo
        [Column("roles_id")] // CORREGIDO: Mapear a la columna real
        [ForeignKey("roles_id")]
        public long? CargoId { get; set; }
        public Cargo? Cargo { get; set; }

        // Constructor por defecto
        public Usuario()
        {
            Estado = 1;
        }

        // Constructor con parámetros
        public Usuario(long id, string nombres, string apellidos, string correo, string contraseña,
                       int estado, Empresa? empresa = null, Cargo? cargo = null)
        {
            Id = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Correo = correo;
            Contraseña = contraseña;
            Estado = estado;

            if (empresa != null)
            {
                Empresa = empresa;
                EmpresaId = empresa.Id;
            }

            Cargo = cargo;
            CargoId = cargo?.Id;
        }

        // Constructor alternativo solo con IDs
        public Usuario(long id, string nombres, string apellidos, string correo, string contraseña,
                       int estado, long empresaId, long? cargoId = null)
        {
            Id = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Correo = correo;
            Contraseña = contraseña;
            Estado = estado;
            EmpresaId = empresaId;
            CargoId = cargoId;
        }
    }
}