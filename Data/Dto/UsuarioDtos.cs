using System.ComponentModel.DataAnnotations;

namespace Api_arquitectura.Data.Dto
{
    public class UsuarioDtos
    {
        // DTO para crear un usuario
        public class UsuarioCreateDto
        {
            [Required(ErrorMessage = "El nombre es requerido")]
            [StringLength(40, ErrorMessage = "El nombre no puede exceder 40 caracteres")]
            public string Nombres { get; set; } = string.Empty;

            [Required(ErrorMessage = "Los apellidos son requeridos")]
            [StringLength(40, ErrorMessage = "Los apellidos no pueden exceder 40 caracteres")]
            public string Apellidos { get; set; } = string.Empty;

            [Required(ErrorMessage = "El correo es requerido")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            [StringLength(40, ErrorMessage = "El correo no puede exceder 40 caracteres")]
            public string Correo { get; set; } = string.Empty;

            [Required(ErrorMessage = "La contraseña es requerida")]
            [StringLength(10, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 10 caracteres")]
            public string Contraseña { get; set; } = string.Empty;

            [Required(ErrorMessage = "El ID de empresa es requerido")]
            public long EmpresaId { get; set; }

            public long? CargoId { get; set; }
        }

        // DTO para actualizar un usuario
        public class UsuarioUpdateDto
        {
            [Required(ErrorMessage = "El nombre es requerido")]
            [StringLength(40, ErrorMessage = "El nombre no puede exceder 40 caracteres")]
            public string Nombres { get; set; } = string.Empty;

            [Required(ErrorMessage = "Los apellidos son requeridos")]
            [StringLength(40, ErrorMessage = "Los apellidos no pueden exceder 40 caracteres")]
            public string Apellidos { get; set; } = string.Empty;

            [Required(ErrorMessage = "El correo es requerido")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            [StringLength(40, ErrorMessage = "El correo no puede exceder 40 caracteres")]
            public string Correo { get; set; } = string.Empty;

            [Required(ErrorMessage = "El ID de empresa es requerido")]
            public long EmpresaId { get; set; }

            public long? CargoId { get; set; }
        }

        // DTO para la respuesta (lectura)
        public class UsuarioResponseDto
        {
            public long Id { get; set; }
            public string Nombres { get; set; } = string.Empty;
            public string Apellidos { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public int Estado { get; set; }
            public long EmpresaId { get; set; }
            public string? NombreEmpresa { get; set; }
            public long? CargoId { get; set; }
            public string? NombreCargo { get; set; }
        }

        // DTO simplificado para listados (autocomplete)
        public class UsuarioListDto
        {
            public long Id { get; set; }
            public string Nombres { get; set; } = string.Empty;
            public string Apellidos { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public string? NombreEmpresa { get; set; }
        }

        // DTO para cambiar estado
        public class CambiarEstadoDto
        {
            [Required(ErrorMessage = "El estado es requerido")]
            [Range(0, 1, ErrorMessage = "El estado debe ser 0 (inactivo) o 1 (activo)")]
            public int Estado { get; set; }
        }
    }
}
