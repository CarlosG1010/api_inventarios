using Api_arquitectura.DTO;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentController : ControllerBase
    {
        private readonly IIncidentService _service;
        private readonly string _uploadPath;

        public IncidentController(IIncidentService service, IConfiguration configuration)
        {
            _service = service;

            // Leer la ruta desde appsettings.json
            _uploadPath = configuration["FileStorage:IncidenciasPath"]
                          ?? throw new InvalidOperationException("La ruta de incidencias no está configurada en appsettings.json");

            // Crear directorio si no existe
            if (!Directory.Exists(_uploadPath))
            {
                try
                {
                    Directory.CreateDirectory(_uploadPath);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"No se pudo crear el directorio: {_uploadPath}. Error: {ex.Message}");
                }
            }
        }

        // -------------------------------------------------------------
        // POST: api/Incident/insert  (Crear incidencia)
        // -------------------------------------------------------------
        [HttpPost("insert")]
        public async Task<IActionResult> Create([FromForm] IncidentCreateDto dto)
        {
            var result = await _service.CreateAsync(dto, _uploadPath);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // -------------------------------------------------------------
        // PUT: api/Incident/update/{id}  (Actualizar incidencia)
        // -------------------------------------------------------------
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(long id, [FromForm] IncidentUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, _uploadPath);
            return result == null ? NotFound() : Ok(result);
        }

        // -------------------------------------------------------------
        // GET: api/Incident/search/{id}  (Obtener por ID)
        // -------------------------------------------------------------
        [HttpGet("search/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var incident = await _service.GetByIdAsync(id);
            return incident == null ? NotFound() : Ok(incident);
        }

        // -------------------------------------------------------------
        // GET: api/Incident/getBySerie/{serie}
        // -------------------------------------------------------------
        [HttpGet("getBySerie/{serie}")]
        public async Task<IActionResult> GetBySerie(string serie)
        {
            var list = await _service.GetByEquipoSerieAsync(serie);
            return Ok(list);
        }

        // -------------------------------------------------------------
        // GET: api/Incident/generated/view-incident/{id}
        // Ver documento PDF adjunto
        // -------------------------------------------------------------
        [HttpGet("generated/view-incident/{id}")]
        public async Task<IActionResult> ViewPdf(long id)
        {
            var incident = await _service.GetByIdAsync(id);

            if (incident == null || string.IsNullOrEmpty(incident.Document))
                return NotFound();

            var fullPath = Path.Combine(_uploadPath, incident.Document);

            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return File(stream, "application/pdf");
        }

        // -------------------------------------------------------------
        // GET: api/Incident/autocomplete?term=xxx
        // -------------------------------------------------------------
        [HttpGet("autocomplete")]
        public async Task<IActionResult> SearchIncidents([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest(new { message = "El término de búsqueda es requerido" });

            var results = await _service.SearchIncidentsAsync(term);
            return Ok(results);
        }

        // -------------------------------------------------------------
        // GET: api/Incident/list?page=1&pageSize=10
        // -------------------------------------------------------------
        [HttpGet("list")]
        public async Task<IActionResult> GetIncidentsPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetAllIncidentsPagedAsync(page, pageSize);
            return Ok(result);
        }

        // -------------------------------------------------------------
        // PATCH: api/Incident/{id}/status
        // Cambiar estado de la incidencia
        // -------------------------------------------------------------
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateIncidentStatus(
            long id,
            [FromBody] UpdateStatusRequest request)
        {
            if (request == null)
                return BadRequest(new { message = "El estado es requerido" });

            var updated = await _service.UpdateIncidentStatusAsync(id, request.Estado);

            if (!updated)
                return NotFound(new { message = $"Incidencia con id {id} no encontrada" });

            return Ok(new
            {
                message = "Estado actualizado correctamente",
                id,
                estado = request.Estado
            });
        }

        // -------------------------------------------------------------
        // GET: api/Incident/test-path
        // Probar acceso a la ruta de red
        // -------------------------------------------------------------
        [HttpGet("test-path")]
        public IActionResult TestPath()
        {
            try
            {
                var exists = Directory.Exists(_uploadPath);
                var canWrite = false;
                string errorMessage = null;

                if (exists)
                {
                    try
                    {
                        var testFile = Path.Combine(_uploadPath, $"test_{Guid.NewGuid()}.txt");
                        System.IO.File.WriteAllText(testFile, "test de escritura");
                        canWrite = System.IO.File.Exists(testFile);
                        if (canWrite) System.IO.File.Delete(testFile);
                    }
                    catch (Exception ex)
                    {
                        errorMessage = ex.Message;
                    }
                }

                return Ok(new
                {
                    path = _uploadPath,
                    directoryExists = exists,
                    canWrite,
                    currentUser = Environment.UserName,
                    machineName = Environment.MachineName,
                    error = errorMessage
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }

    // -------------------------------------
    // DTO para actualización de estado
    // -------------------------------------
    public class UpdateStatusRequest
    {
        public int Estado { get; set; }
    }
}