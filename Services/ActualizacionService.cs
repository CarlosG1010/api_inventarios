using Api_arquitectura.Data.Dto;
using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;

namespace Api_arquitectura.Services
{
    public class ActualizacionService : IActualizacionService
    {
        private readonly IActualizacionRepository _repo;
        private readonly ILogger<ActualizacionService>? _logger;

        public ActualizacionService(
            IActualizacionRepository repo,
            ILogger<ActualizacionService>? logger = null)
        {
            _repo = repo;
            _logger = logger;
        }

        private async Task<string?> SaveFileAsync(IFormFile? file, string uploadPath)
        {
            if (file == null || file.Length == 0) return null;

            try
            {
                // Validar que la ruta de red sea accesible
                if (!Directory.Exists(uploadPath))
                {
                    _logger?.LogInformation("Creando directorio: {Path}", uploadPath);
                    Directory.CreateDirectory(uploadPath);
                }

                // Validar extensiones permitidas
                var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".docx", ".xlsx", ".zip" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    throw new InvalidOperationException($"Extensión no permitida: {extension}");
                }

                // Validar tamaño máximo (ejemplo: 10MB)
                if (file.Length > 10 * 1024 * 1024)
                {
                    throw new InvalidOperationException("El archivo excede el tamaño máximo permitido (10MB)");
                }

                var randomName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{extension}";
                var fullPath = Path.Combine(uploadPath, randomName);

                _logger?.LogInformation("Guardando archivo en: {Path}", fullPath);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger?.LogInformation("Archivo guardado exitosamente: {FileName}", randomName);
                return randomName;
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger?.LogError(ex, "Sin permisos para acceder a: {Path}", uploadPath);
                throw new UnauthorizedAccessException($"No hay permisos para escribir en la ruta: {uploadPath}", ex);
            }
            catch (IOException ex)
            {
                _logger?.LogError(ex, "Error de I/O al guardar archivo en: {Path}", uploadPath);
                throw new IOException($"Error al acceder a la ruta de red: {uploadPath}", ex);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error inesperado al guardar archivo");
                throw;
            }
        }

        private void DeleteFileIfExists(string uploadPath, string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            try
            {
                var fullPath = Path.Combine(uploadPath, fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger?.LogInformation("Archivo eliminado: {FileName}", fileName);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "No se pudo eliminar el archivo: {FileName}", fileName);
                // No lanzar excepción para no interrumpir el proceso
            }
        }

        private ActualizacionResponseDto MapToDto(Actualizacion entity)
        {
            return new ActualizacionResponseDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Serie = entity.Serie,
                Model = entity.Model,
                Marca = entity.Marca,
                FCompra = entity.FCompra,
                Observaciones = entity.Observaciones,
                Facturas = entity.Facturas,
                Orden_compra = entity.Orden_compra,
                EquipoId = entity.EquipoId,
                EquipoSerie = entity.Equipo?.Serie,
                EquipoHostname = entity.Equipo?.Hostname
            };
        }

        public async Task<ActualizacionResponseDto> CreateAsync(ActualizacionCreateDto dto, string uploadPath)
        {
            var fileName = await SaveFileAsync(dto.File, uploadPath);

            var entity = new Actualizacion
            {
                Nombre = dto.Nombre,
                Serie = dto.Serie,
                Model = dto.Model,
                Marca = dto.Marca,
                FCompra = dto.FCompra,
                Orden_compra = dto.Orden_compra,
                Observaciones = dto.Observaciones,
                Facturas = fileName,
                EquipoId = dto.EquipoId
            };

            var result = await _repo.AddAsync(entity);
            return MapToDto(result);
        }

        public async Task<ActualizacionResponseDto?> UpdateAsync(long id, ActualizacionUpdateDto dto, string uploadPath)
        {
            var actualizacion = await _repo.GetByIdAsync(id);
            if (actualizacion == null) return null;

            // Si hay un nuevo archivo, eliminar el anterior
            if (dto.File != null && !string.IsNullOrEmpty(actualizacion.Facturas))
            {
                DeleteFileIfExists(uploadPath, actualizacion.Facturas);
            }

            // Guardar nuevo archivo si existe
            if (dto.File != null)
            {
                actualizacion.Facturas = await SaveFileAsync(dto.File, uploadPath);
            }

            actualizacion.Nombre = dto.Nombre;
            actualizacion.Serie = dto.Serie;
            actualizacion.Model = dto.Model;
            actualizacion.Marca = dto.Marca;
            actualizacion.FCompra = dto.FCompra;
            actualizacion.Orden_compra = dto.Orden_compra;
            actualizacion.Observaciones = dto.Observaciones;
            actualizacion.EquipoId = dto.EquipoId;

            await _repo.UpdateAsync(actualizacion);
            return MapToDto(actualizacion);
        }

        public async Task<ActualizacionResponseDto?> GetByIdAsync(long id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<IEnumerable<ActualizacionResponseDto>> GetAllDescendingAsync()
        {
            var entities = await _repo.GetAllDescendingAsync();
            return entities.Select(MapToDto);
        }

        public async Task<IEnumerable<ActualizacionResponseDto>> GetByEquipoSerieAsync(string serie)
        {
            var entities = await _repo.GetByEquipoSerieAsync(serie);
            return entities.Select(MapToDto);
        }
    }
}