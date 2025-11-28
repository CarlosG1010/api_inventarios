using Api_arquitectura.Entity;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;
using static Api_arquitectura.Data.Dto.UsuarioDtos;

namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        // GET: api/usuario
        [HttpGet("listAll")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> List()
        {
            var usuarios = await _service.FindAllAsync();
            var usuariosDto = usuarios.Select(u => new UsuarioResponseDto
            {
                Id = u.Id,
                Nombres = u.Nombres,
                Apellidos = u.Apellidos,
                Correo = u.Correo,
                Estado = u.Estado,
                EmpresaId = u.EmpresaId,
                NombreEmpresa = u.Empresa?.NomEmpresa,
                CargoId = u.CargoId,
                NombreCargo = u.Cargo?.name_cargo
            });
            return Ok(usuariosDto);
        }

        // GET: api/usuario/descendente
        [HttpGet("descendente")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> ListAllUsersDes()
        {
            var usuarios = await _service.ListAllUsersDescAsync();
            var usuariosDto = usuarios.Select(u => new UsuarioResponseDto
            {
                Id = u.Id,
                Nombres = u.Nombres,
                Apellidos = u.Apellidos,
                Correo = u.Correo,
                Estado = u.Estado,
                EmpresaId = u.EmpresaId,
                NombreEmpresa = u.Empresa?.NomEmpresa,
                CargoId = u.CargoId,
                NombreCargo = u.Cargo?.name_cargo
            });
            return Ok(usuariosDto);
        }

        // GET: api/usuario/autocomplete?nombres=Juan
        [HttpGet("autocomplete")]
        public async Task<ActionResult<IEnumerable<UsuarioListDto>>> Autocompletar([FromQuery] string nombres)
        {
            if (string.IsNullOrWhiteSpace(nombres))
            {
                return BadRequest(new { error = "El parámetro 'nombres' es requerido" });
            }

            var usuarios = await _service.BuscarPorNombresAsync(nombres);
            var usuariosDto = usuarios.Select(u => new UsuarioListDto
            {
                Id = u.Id,
                Nombres = u.Nombres,
                Apellidos = u.Apellidos,
                Correo = u.Correo,
                NombreEmpresa = u.Empresa?.NomEmpresa
            });
            return Ok(usuariosDto);
        }

        // POST: api/usuario
        [HttpPost("insert")]
        public async Task<IActionResult> Insert([FromBody] UsuarioCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { errores });
            }

            try
            {
                var usuario = new Usuario
                {
                    Nombres = dto.Nombres,
                    Apellidos = dto.Apellidos,
                    Correo = dto.Correo,
                    Contraseña = dto.Contraseña,
                    EmpresaId = dto.EmpresaId,
                    CargoId = dto.CargoId,
                    Estado = 1
                };

                await _service.InsertAsync(usuario);

                var usuarioCreado = await _service.FindByIdAsync(usuario.Id);
                var responseDto = new UsuarioResponseDto
                {
                    Id = usuarioCreado!.Id,
                    Nombres = usuarioCreado.Nombres,
                    Apellidos = usuarioCreado.Apellidos,
                    Correo = usuarioCreado.Correo,
                    Estado = usuarioCreado.Estado,
                    EmpresaId = usuarioCreado.EmpresaId,
                    NombreEmpresa = usuarioCreado.Empresa?.NomEmpresa,
                    CargoId = usuarioCreado.CargoId,
                    NombreCargo = usuarioCreado.Cargo?.name_cargo
                };

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = usuario.Id },
                    new
                    {
                        mensaje = "Usuario registrado exitosamente",
                        usuario = responseDto
                    });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    mensaje = "No se ha podido registrar en la base de datos",
                    error = e.Message
                });
            }
        }

        // GET: api/usuario/{id}
        [HttpGet("findByID/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var usuario = await _service.FindByIdAsync(id);
            if (usuario == null)
            {
                return NotFound(new { error = $"No se encuentra usuario con el ID: {id}" });
            }

            var usuarioDto = new UsuarioResponseDto
            {
                Id = usuario.Id,
                Nombres = usuario.Nombres,
                Apellidos = usuario.Apellidos,
                Correo = usuario.Correo,
                Estado = usuario.Estado,
                EmpresaId = usuario.EmpresaId,
                NombreEmpresa = usuario.Empresa?.NomEmpresa,
                CargoId = usuario.CargoId,
                NombreCargo = usuario.Cargo?.name_cargo
            };
            return Ok(usuarioDto);
        }

        // PUT: api/usuario/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UsuarioUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { errores });
            }

            try
            {
                var usuario = await _service.FindByIdAsync(id);
                if (usuario == null)
                {
                    return NotFound(new { error = "Usuario no se encuentra en la base de datos." });
                }

                usuario.Nombres = dto.Nombres;
                usuario.Apellidos = dto.Apellidos;
                usuario.Correo = dto.Correo;
                usuario.EmpresaId = dto.EmpresaId;
                usuario.CargoId = dto.CargoId;

                await _service.UpdateAsync(usuario);

                var usuarioActualizado = await _service.FindByIdAsync(id);
                var responseDto = new UsuarioResponseDto
                {
                    Id = usuarioActualizado!.Id,
                    Nombres = usuarioActualizado.Nombres,
                    Apellidos = usuarioActualizado.Apellidos,
                    Correo = usuarioActualizado.Correo,
                    Estado = usuarioActualizado.Estado,
                    EmpresaId = usuarioActualizado.EmpresaId,
                    NombreEmpresa = usuarioActualizado.Empresa?.NomEmpresa,
                    CargoId = usuarioActualizado.CargoId,
                    NombreCargo = usuarioActualizado.Cargo?.name_cargo
                };

                return Ok(new
                {
                    mensaje = "Usuario actualizado correctamente",
                    usuario = responseDto
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al actualizar el usuario",
                    error = e.Message
                });
            }
        }

        // PATCH: api/usuario/{id}/estado
        [HttpPatch("cambiar-estado")]
        public async Task<ActionResult<UsuarioResponseDto>> CambiarEstadoUsuario(
            [FromQuery] long id,
            [FromQuery] int estado)

            {
            // Validación de parámetros
            if (id <= 0)
            {
                return BadRequest(new { error = "El ID debe ser mayor a 0" });
            }

            if (estado < 0 || estado > 1)
            {
                return BadRequest(new { error = "El estado debe ser 0 (inactivo) o 1 (activo)" });
            }

            try
            {
                var usuario = await _service.CambiarEstadoAsync(id, estado);
                var usuarioDto = new UsuarioResponseDto
                {
                    Id = usuario.Id,
                    Nombres = usuario.Nombres,
                    Apellidos = usuario.Apellidos,
                    Correo = usuario.Correo,
                    Estado = usuario.Estado,
                    EmpresaId = usuario.EmpresaId,
                    NombreEmpresa = usuario.Empresa?.NomEmpresa,
                    CargoId = usuario.CargoId,
                    NombreCargo = usuario.Cargo?.name_cargo
                };

                return Ok(new
                {
                    mensaje = $"Estado cambiado a {(usuarioDto.Estado == 1 ? "ACTIVO" : "DE BAJA")}",
                    usuario = usuarioDto
                });
            }
            catch (InvalidOperationException e)
            {
                return NotFound(new { error = e.Message });
            }
        }

        // GET: api/usuario/buscar?empresaId=1&estado=1
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> ListarPorEmpresaYEstado(
            [FromQuery] long empresaId,
            [FromQuery] int estado)
        {
            if (empresaId <= 0)
            {
                return BadRequest(new { error = "El ID de empresa debe ser mayor a 0" });
            }

            if (estado < 0 || estado > 1)
            {
                return BadRequest(new { error = "El estado debe ser 0 o 1" });
            }

            var usuarios = await _service.ListarPorEmpresaYEstadoAsync(empresaId, estado);
            var usuariosDto = usuarios.Select(u => new UsuarioResponseDto
            {
                Id = u.Id,
                Nombres = u.Nombres,
                Apellidos = u.Apellidos,
                Correo = u.Correo,
                Estado = u.Estado,
                EmpresaId = u.EmpresaId,
                NombreEmpresa = u.Empresa?.NomEmpresa,
                CargoId = u.CargoId,
                NombreCargo = u.Cargo?.name_cargo
            });
            return Ok(usuariosDto);
        }

        // GET: api/usuario/export/excel
        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var excelData = await _service.ExportAllUsersToExcelAsync();

                return File(
                    excelData,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"usuarios_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    error = "Error al generar el archivo Excel",
                    detalle = e.Message
                });
            }
        }
    }
}