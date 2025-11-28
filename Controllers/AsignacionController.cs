using Api_arquitectura.Data.Dto;
using Api_arquitectura.Entity;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AsignacionController : ControllerBase
    {
        private readonly IAsignacionService _service;

        public AsignacionController(IAsignacionService service)
        {
            _service = service;
        }

        [HttpGet("listAll")]
        public async Task<IActionResult> ListAll()
        {
            try
            {
                var asignaciones = await _service.FindAllAsync();
                return Ok(new
                {
                    success = true,
                    data = asignaciones,
                    message = "Asignaciones obtenidas correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("estado/{estado}")]
        public async Task<IActionResult> ListByEstado(int estado)
        {
            try
            {
                var asignaciones = await _service.FindByEstadoAsync(estado);
                string estadoTexto = estado == 1 ? "vigentes" : "devueltas";
                return Ok(new
                {
                    success = true,
                    data = asignaciones,
                    message = $"Asignaciones {estadoTexto} obtenidas correctamente"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPost("insert")]
        public async Task<IActionResult> Insert([FromBody] CreateAsignacionDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "Datos de entrada inválidos",
                        details = ModelState
                    });
                }

                var asignacion = new Asignacion
                {
                    CodeAsigned = dto.CodeAsigned,
                    Observaciones = dto.Observaciones,
                    FPrestamo = dto.FPrestamo,
                    Ubicacion = dto.Ubicacion,
                    EquipoId = dto.EquipoId,
                    UsuarioId = dto.UsuarioId,
                    StPrestamo = 1,
                    FDevolucion = null
                };

                var nueva = await _service.InsertAsync(asignacion);
                return CreatedAtAction(nameof(Buscar), new { id = nueva.Id }, new
                {
                    success = true,
                    data = nueva,
                    message = "Asignación creada correctamente"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("search/{id}")]
        public async Task<IActionResult> Buscar(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "El ID debe ser mayor a 0"
                    });
                }

                var asignacion = await _service.FindByIdAsync(id);
                if (asignacion == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        error = $"No se encuentra asignación con el ID: {id}"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = asignacion,
                    message = "Asignación encontrada correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateAsignacionDTO dto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "El ID debe ser mayor a 0"
                    });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "Datos de entrada inválidos",
                        details = ModelState
                    });
                }

                var asignacion = await _service.FindByIdAsync(id);
                if (asignacion == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        error = $"No se encuentra asignación con el ID: {id}"
                    });
                }

                var asignacionActualizada = new Asignacion
                {
                    Id = id,
                    CodeAsigned = dto.CodeAsigned,
                    Observaciones = dto.Observaciones,
                    FPrestamo = dto.FPrestamo,
                    Ubicacion = dto.Ubicacion,
                    StPrestamo = dto.StPrestamo,
                    EquipoId = dto.EquipoId,
                    UsuarioId = dto.UsuarioId
                };

                var updated = await _service.UpdateAsync(asignacionActualizada);
                return Ok(new
                {
                    success = true,
                    data = updated,
                    message = "Asignación actualizada correctamente"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "El ID debe ser mayor a 0"
                    });
                }

                var asignacion = await _service.FindByIdAsync(id);
                if (asignacion == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        error = $"No se encuentra asignación con el ID: {id}"
                    });
                }

                await _service.DeleteAsync(id);
                return Ok(new
                {
                    success = true,
                    message = "Asignación eliminada correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPatch("estado/{id}/{estado}")]
        public async Task<IActionResult> CambiarEstado(long id, int estado)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "El ID debe ser mayor a 0"
                    });
                }

                var asignacion = await _service.CambiarEstadoAsync(id, estado);
                if (asignacion == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        error = $"No se encuentra asignación con el ID: {id}"
                    });
                }

                string estadoTexto = estado == 1 ? "vigente" : "devuelto";
                return Ok(new
                {
                    success = true,
                    data = asignacion,
                    message = $"Estado cambiado a {estadoTexto} correctamente"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        // CASO 2: Nuevo endpoint para cerrar asignación
        [HttpPost("cerrar/{id}")]
        public async Task<IActionResult> CerrarAsignacion(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "El ID debe ser mayor a 0"
                    });
                }

                var asignacion = await _service.CerrarAsignacionAsync(id);

                return Ok(new
                {
                    success = true,
                    data = asignacion,
                    message = "Asignación cerrada correctamente. Estado cambiado a 0 y fecha de devolución registrada."
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("pdf/{id}")]
        public async Task<IActionResult> GeneratePdf(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "El ID debe ser mayor a 0"
                    });
                }

                var pdfBytes = await _service.GeneratePdfAsync(id);
                return File(pdfBytes, "application/pdf", $"Asignacion_{id}.pdf");
            }
            catch (ArgumentException ex)
            {
                return NotFound(new
                {
                    success = false,
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAsignacionesByUsuarioId(long usuarioId)
        {
            try
            {
                var result = await _service.GetAsignacionesByUsuarioIdAsync(usuarioId);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"No se encontró el usuario con ID {usuarioId}"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Asignaciones obtenidas exitosamente",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al obtener las asignaciones",
                    error = ex.Message
                });
            }
        }
    }
}