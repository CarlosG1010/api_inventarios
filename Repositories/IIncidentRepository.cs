using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IIncidentRepository
    {
        Task<Incidents> AddAsync(Incidents incident);
        Task<Incidents?> GetByIdAsync(long id);
        Task<IEnumerable<Incidents>> GetByEquipoSerieAsync(string serie);
        Task UpdateAsync(Incidents incident);
        Task<IEnumerable<Incidents>> SearchIncidentsAsync(string searchTerm);
        Task<(IEnumerable<Incidents> incidents, int totalCount)> GetAllIncidentsPagedAsync(int page, int pageSize);
        Task<bool> UpdateIncidentStatusAsync(long id, int estado);
    }
}
