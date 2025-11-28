using Api_arquitectura.Data.Dto;
using Api_arquitectura.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api_arquitectura.Controllers
{

        [ApiController]
        [Route("api/[controller]")]
        public class ActualizacionController : ControllerBase
        {
            private readonly IActualizacionService _service;
            private readonly IConfiguration _configuration;
            private readonly string _uploadPath;

        public ActualizacionController(IActualizacionService service, IConfiguration configuration)
        {
            _service = service;
            _configuration = configuration;

            // Leer la ruta desde appsettings.json
            _uploadPath = configuration["FileStorage:ActualizacionesPath"]
                ?? throw new InvalidOperationException("La ruta de actualizaciones no está configurada en appsettings.json");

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

        [HttpPost("insert")]
            public async Task<IActionResult> Create([FromForm] ActualizacionCreateDto dto)
            {
                try
                {
                    var result = await _service.CreateAsync(dto, _uploadPath);
                    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
                }
                catch (UnauthorizedAccessException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "No hay permisos para acceder a la ruta de red",
                        error = ex.Message
                    });
                }
                catch (IOException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error al acceder a la ruta de red",
                        error = ex.Message
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error al crear actualización",
                        error = ex.Message
                    });
                }
            }

            [HttpPut("update/byId/{id}")]
            public async Task<IActionResult> Update(long id, [FromForm] ActualizacionUpdateDto dto)
            {
                try
                {
                    var result = await _service.UpdateAsync(id, dto, _uploadPath);
                    return result == null ? NotFound() : Ok(result);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error al actualizar",
                        error = ex.Message
                    });
                }
            }

            [HttpGet("search/byId/{id}")]
            public async Task<IActionResult> GetById(long id)
            {
                var actualizacion = await _service.GetByIdAsync(id);
                return actualizacion == null ? NotFound() : Ok(actualizacion);
            }

            [HttpGet("list")]
            public async Task<IActionResult> GetAllDescending()
            {
                var list = await _service.GetAllDescendingAsync();
                return Ok(list);
            }

            [HttpGet("searchBySerie/{serie}")]
            public async Task<IActionResult> GetBySerie(string serie)
            {
                var list = await _service.GetByEquipoSerieAsync(serie);
                return Ok(list);
            }

 
            [HttpGet("view")]
            public IActionResult ViewFile([FromQuery] string type, [FromQuery] string fileName)
            {
                try
                {
                    // Obtener la ruta base según el tipo
                    var basePath = GetBasePath(type);

                    if (string.IsNullOrEmpty(basePath))
                        return BadRequest(new { message = "Tipo de archivo no válido" });

                    var filePath = Path.Combine(basePath, fileName);

                    if (!System.IO.File.Exists(filePath))
                        return NotFound(new { message = "Archivo no encontrado" });

                    var extension = Path.GetExtension(fileName).ToLowerInvariant();
                    var contentType = GetContentType(extension);
                    var fileBytes = System.IO.File.ReadAllBytes(filePath);

                    return File(fileBytes, contentType);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error al mostrar archivo",
                        error = ex.Message
                    });
                }
            }

            [HttpGet("download/{fileName}")]
            public IActionResult DownloadFile(string fileName)
            {
                try
                {
                    var filePath = Path.Combine(_uploadPath, fileName);

                    if (!System.IO.File.Exists(filePath))
                        return NotFound(new { message = "Archivo no encontrado" });

                    var fileBytes = System.IO.File.ReadAllBytes(filePath);
                    var contentType = "application/octet-stream";

                    return File(fileBytes, contentType, fileName);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error al descargar archivo",
                        error = ex.Message
                    });
                }
            }

            [HttpGet("view/{fileName}")]
            public IActionResult ViewFileSimple(string fileName)
            {
                try
                {
                    var filePath = Path.Combine(_uploadPath, fileName);

                    if (!System.IO.File.Exists(filePath))
                        return NotFound(new { message = "Archivo no encontrado" });

                    var extension = Path.GetExtension(fileName).ToLowerInvariant();
                    var contentType = GetContentType(extension);
                    var fileBytes = System.IO.File.ReadAllBytes(filePath);

                    return File(fileBytes, contentType);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error al mostrar archivo",
                        error = ex.Message
                    });
                }
            }

            private string? GetBasePath(string type)
            {
                return type?.ToLower() switch
                {
                    "actualizaciones" => _configuration["FileStorage:ActualizacionesPath"],
                    "incidencias" => _configuration["FileStorage:IncidenciasPath"],
                    "imagenes" => _configuration["FileStorage:ImagenesPath"],
                    _ => null
                };
            }

            private static string GetContentType(string extension)
            {
                return extension switch
                {
                    // Imágenes
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    ".webp" => "image/webp",
                    ".svg" => "image/svg+xml",
                    ".ico" => "image/x-icon",

                    // Documentos
                    ".pdf" => "application/pdf",
                    ".doc" => "application/msword",
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".xls" => "application/vnd.ms-excel",
                    ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    ".ppt" => "application/vnd.ms-powerpoint",
                    ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",

                    // Texto
                    ".txt" => "text/plain",
                    ".csv" => "text/csv",
                    ".xml" => "application/xml",
                    ".json" => "application/json",

                    // Archivos comprimidos
                    ".zip" => "application/zip",
                    ".rar" => "application/x-rar-compressed",
                    ".7z" => "application/x-7z-compressed",

                    // Default
                    _ => "application/octet-stream"
                };
            }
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
}

