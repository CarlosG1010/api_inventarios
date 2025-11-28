using Api_arquitectura.Data.Dto;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipoController : ControllerBase
    {
        private readonly IEquipoService _equipoService;
        private readonly ILogger<EquipoController> _logger;

        public EquipoController(IEquipoService equipoService, ILogger<EquipoController> logger)
        {
            _equipoService = equipoService;
            _logger = logger;
        }

        // GET: api/Equipo/listAll
        [HttpGet("listAll")]
        public async Task<ActionResult<IEnumerable<EquipoResponseDto>>> GetAllEquipos()
        {
            try
            {
                var equipos = await _equipoService.GetAllEquiposAsync();
                return Ok(equipos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los equipos");
                return StatusCode(500, new { message = "Error al obtener equipos", error = ex.Message });
            }
        }

        // GET: api/Equipo/buscar/{id}
        [HttpGet("buscar/{id}")]
        public async Task<ActionResult<EquipoResponseDto>> GetEquipoById(long id)
        {
            try
            {
                var equipo = await _equipoService.GetEquipoByIdAsync(id);
                if (equipo == null)
                    return NotFound(new { message = $"Equipo con ID {id} no encontrado" });

                return Ok(equipo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener equipo por ID: {Id}", id);
                return StatusCode(500, new { message = "Error al obtener equipo", error = ex.Message });
            }
        }

        // POST: api/Equipo/insert
        [HttpPost("insert")]
        public async Task<ActionResult<EquipoResponseDto>> CreateEquipo([FromBody] EquipoDTO equipoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdEquipo = await _equipoService.CreateEquipoAsync(equipoDto);
                return CreatedAtAction(nameof(GetEquipoById), new { id = createdEquipo.Id }, createdEquipo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear equipo");
                return StatusCode(500, new { message = "Error al crear equipo", error = ex.Message });
            }
        }

        // PUT: api/Equipo/update/{id}
        [HttpPut("update/{id}")]
        public async Task<ActionResult<EquipoResponseDto>> UpdateEquipo(long id, [FromBody] UpdateEquipoDto equipoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updatedEquipo = await _equipoService.UpdateEquipoAsync(id, equipoDto);
                if (updatedEquipo == null)
                    return NotFound(new { message = $"Equipo con ID {id} no encontrado" });

                return Ok(updatedEquipo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar equipo ID: {Id}", id);
                return StatusCode(500, new { message = "Error al actualizar equipo", error = ex.Message });
            }
        }

        // DELETE: api/Equipo/delete/{id}
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteEquipo(long id)
        {
            try
            {
                var result = await _equipoService.DeleteEquipoAsync(id);
                if (!result)
                    return NotFound(new { message = $"Equipo con ID {id} no encontrado" });

                return Ok(new { message = "Equipo eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar equipo ID: {Id}", id);
                return StatusCode(500, new { message = "Error al eliminar equipo", error = ex.Message });
            }
        }

        // GET: api/Equipo/disponibles
        [HttpGet("disponibles")]
        public async Task<ActionResult<IEnumerable<EquipoAutocompleteDto>>> GetEquiposDisponibles([FromQuery] string? query = null)
        {
            try
            {
                var equipos = await _equipoService.GetEquiposDisponiblesAsync(query);
                return Ok(equipos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener equipos disponibles");
                return StatusCode(500, new { message = "Error al obtener equipos disponibles", error = ex.Message });
            }
        }

        // GET: api/Equipo/export/excel
        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var excelBytes = await _equipoService.GenerateEquiposExcelAsync();
                var fileName = $"Equipos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al exportar equipos a Excel");
                return StatusCode(500, new { message = "Error al generar archivo Excel", error = ex.Message });
            }
        }

        // GET: api/Equipo/barcode/{serie}
        [HttpGet("barcode/{serie}")]
        public async Task<IActionResult> GetBarcode(string serie)
        {
            try
            {
                var barcodeBytes = await _equipoService.GenerateBarcodeAsync(serie);
                return File(barcodeBytes, "image/png", $"Barcode_{serie}.png");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar código de barras para serie: {Serie}", serie);
                return StatusCode(500, new { message = "Error al generar código de barras", error = ex.Message });
            }
        }

        // GET: api/Equipo/filtrar?empresaId=1&estado=2
        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<EquipoResponseDto>>> FiltrarPorEmpresaYEstado(
            [FromQuery] long empresaId,
            [FromQuery] int estado)
        {
            try
            {
                // Validar parámetros
                if (empresaId <= 0)
                    return BadRequest(new { message = "EmpresaId debe ser mayor a 0" });

                if (estado < 0)
                    return BadRequest(new { message = "Estado debe ser un valor válido" });

                _logger.LogInformation("Filtrando equipos por EmpresaId: {EmpresaId} y Estado: {Estado}", empresaId, estado);

                var equipos = await _equipoService.ListarEquiposPorEmpresaYEstadoAsync(empresaId, estado);

                return Ok(new
                {
                    success = true,
                    count = equipos.Count(),
                    data = equipos
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al filtrar equipos por empresa y estado");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al filtrar equipos",
                    error = ex.Message
                });
            }
        }

        // GET: api/Equipo/paginados?pageNumber=1&pageSize=10

        [HttpGet("paginados")]
        public async Task<ActionResult<EquiposPaginadosResponseDto>> GetEquiposPaginados(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)

        {
            try
            {
                // Validar parámetros
                if (pageNumber < 1)
                {
                    return BadRequest(new { message = "El número de página debe ser mayor o igual a 1" });
                }

                if (pageSize < 1 || pageSize > 100)
                {
                    return BadRequest(new { message = "El tamaño de página debe estar entre 1 y 100" });
                }

                _logger.LogInformation("Solicitando equipos paginados - Página: {PageNumber}, Tamaño: {PageSize}",
                    pageNumber, pageSize);

                var resultado = await _equipoService.GetEquiposPaginadosAsync(pageNumber, pageSize);

                return Ok(new
                {
                    success = true,
                    data = resultado.Equipos,
                    pagination = new
                    {
                        currentPage = resultado.PageNumber,
                        pageSize = resultado.PageSize,
                        totalCount = resultado.TotalCount,
                        totalPages = resultado.TotalPages,
                        hasPreviousPage = resultado.HasPreviousPage,
                        hasNextPage = resultado.HasNextPage
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener equipos paginados");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al obtener equipos paginados",
                    error = ex.Message
                });
            }
        }

        [HttpGet("detalle-completo/{id}")]
        [ProducesResponseType(typeof(EquipoDetalleCompletoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EquipoDetalleCompletoDto>> GetDetalleCompleto(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "El ID del equipo debe ser mayor a 0"
                    });
                }

                _logger.LogInformation("Solicitando detalle completo del equipo ID: {Id}", id);

                var detalleCompleto = await _equipoService.GetDetalleCompletoAsync(id);

                if (detalleCompleto == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"No se encontró el equipo con ID {id}"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Detalle completo obtenido exitosamente",
                    data = detalleCompleto
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalle completo del equipo ID: {Id}", id);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al obtener el detalle completo del equipo",
                    error = ex.Message
                });
            }
        }
    }
}