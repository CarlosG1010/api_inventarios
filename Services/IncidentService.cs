using Api_arquitectura.DTO;
using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;
using static Api_arquitectura.Services.IIncidentService;

namespace Api_arquitectura.Services
{
    public class IncidentService : IIncidentService
    {
        private readonly IIncidentRepository _repo;

        public IncidentService(IIncidentRepository repo) => _repo = repo;

        private async Task<string?> SaveFileAsync(IFormFile? file, string uploadPath)
        {
            if (file == null || file.Length == 0) return null;

            // Asegurar que el directorio existe
            Directory.CreateDirectory(uploadPath);

            // Generar nombre único para el archivo
            var randomName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadPath, randomName);

            // Guardar el archivo
            using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);

            return randomName;
        }

        public async Task<Incidents> CreateAsync(IncidentCreateDto dto, string uploadPath)
        {
            var fileName = await SaveFileAsync(dto.File, uploadPath);
            var entity = new Incidents
            {
                Titulo = dto.Titulo,
                Detalle = dto.Detalle,
                FechaIncidencia = dto.FechaIncidencia,
                Document = fileName,
                EquipoId = dto.EquipoId,
                IncidentTypeId = dto.IncidentTypeId
            };
            return await _repo.AddAsync(entity);
        }

        public Task<Incidents?> GetByIdAsync(long id) => _repo.GetByIdAsync(id);

        public Task<IEnumerable<Incidents>> GetByEquipoSerieAsync(string serie) =>
            _repo.GetByEquipoSerieAsync(serie);

        public async Task<Incidents?> UpdateAsync(long id, IncidentUpdateDto dto, string uploadPath)
        {
            var incident = await _repo.GetByIdAsync(id);
            if (incident == null) return null;

            // Eliminar archivo anterior si se solicita
            if (dto.EliminarAdjunto && incident.Document != null)
            {
                var oldPath = Path.Combine(uploadPath, incident.Document);
                if (File.Exists(oldPath))
                {
                    try
                    {
                        File.Delete(oldPath);
                    }
                    catch
                    {
                        // Log error pero continuar
                    }
                }
                incident.Document = null;
            }

            // Reemplazar adjunto si hay nuevo archivo
            if (dto.File != null)
            {
                // Eliminar archivo anterior si existe
                if (incident.Document != null)
                {
                    var oldPath = Path.Combine(uploadPath, incident.Document);
                    if (File.Exists(oldPath))
                    {
                        try
                        {
                            File.Delete(oldPath);
                        }
                        catch
                        {
                            // Log error pero continuar
                        }
                    }
                }
                incident.Document = await SaveFileAsync(dto.File, uploadPath);
            }

            // Actualizar campos
            incident.Titulo = dto.Titulo;
            incident.Detalle = dto.Detalle;
            incident.FechaIncidencia = dto.FechaIncidencia;
            incident.EquipoId = dto.EquipoId;
            incident.IncidentTypeId = dto.IncidentTypeId;

            await _repo.UpdateAsync(incident);
            return incident;
        }

        public async Task<IEnumerable<Incidents>> SearchIncidentsAsync(string searchTerm)
        {
            return await _repo.SearchIncidentsAsync(searchTerm);
        }

        public async Task<PagedResult<Incidents>> GetAllIncidentsPagedAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; // Límite máximo

            var (incidents, totalCount) = await _repo.GetAllIncidentsPagedAsync(page, pageSize);

            return new PagedResult<Incidents>(incidents, totalCount, page, pageSize);
        }

        public async Task<bool> UpdateIncidentStatusAsync(long id, int estado)
        {
            return await _repo.UpdateIncidentStatusAsync(id, estado);
        }
    }
}