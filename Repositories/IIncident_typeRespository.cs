using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IIncident_typeRespository
    {
        Task<IncidentType?> FindByIdAsync(long id);
        Task<IEnumerable<IncidentType>> FindAllAsync();
        Task<IncidentType> CreateAsync(IncidentType incidentType);
        Task<IncidentType> UpdateAsync(IncidentType incidentType);
        Task<bool> DeleteAsync(long id);
        Task<bool> ExistsAsync(long id);
    }
}
