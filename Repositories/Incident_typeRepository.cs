using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class Incident_typeRepository : IIncident_typeRespository
    {
        private readonly ApplicationDbContext _context;

        public Incident_typeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IncidentType?> FindByIdAsync(long id)
        {
            return await _context.IncidentTypes.FindAsync(id);
        }

        public async Task<IEnumerable<IncidentType>> FindAllAsync()
        {
            return await _context.IncidentTypes.ToListAsync();
        }

        public async Task<IncidentType> CreateAsync(IncidentType incidentType)
        {
            _context.IncidentTypes.Add(incidentType);
            await _context.SaveChangesAsync();
            return incidentType;
        }

        public async Task<IncidentType> UpdateAsync(IncidentType incidentType)
        {
            _context.Entry(incidentType).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return incidentType;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var incidentType = await _context.IncidentTypes.FindAsync(id);
            if (incidentType == null)
                return false;

            _context.IncidentTypes.Remove(incidentType);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(long id)
        {
            return await _context.IncidentTypes.AnyAsync(e => e.Id == id);
        }
    }
}
