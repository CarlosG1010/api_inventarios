
using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;


namespace Api_arquitectura.Services
{
    public class Incident_typeService : IIncident_typeService
    {
        private readonly IIncident_typeRespository _repository;

        public Incident_typeService(IIncident_typeRespository repository)
        {
            _repository = repository;
        }

        public async Task<IncidentType?> FindByIdAsync(long id)
        {
            return await _repository.FindByIdAsync(id);
        }

        public async Task<IEnumerable<IncidentType>> FindAllAsync()
        {
            return await _repository.FindAllAsync();
        }

        public async Task<IncidentType> CreateAsync(IncidentType incidentType)
        {
            // Aquí puedes agregar lógica de negocio adicional
            return await _repository.CreateAsync(incidentType);
        }

        public async Task<IncidentType> UpdateAsync(IncidentType incidentType)
        {
            // Aquí puedes agregar lógica de negocio adicional
            return await _repository.UpdateAsync(incidentType);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(long id)
        {
            return await _repository.ExistsAsync(id);
        }
    }
}