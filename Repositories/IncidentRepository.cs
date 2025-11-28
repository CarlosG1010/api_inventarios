using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly ApplicationDbContext _context;
        public IncidentRepository(ApplicationDbContext context) => _context = context;

        public async Task<Incidents> AddAsync(Incidents incident)
        {
            _context.Incidents.Add(incident);
            await _context.SaveChangesAsync();
            return incident;
        }

        public Task<Incidents?> GetByIdAsync(long id) =>
            _context.Incidents.Include(i => i.Equipo).FirstOrDefaultAsync(x => x.Id == id);

        public async Task<IEnumerable<Incidents>> GetByEquipoSerieAsync(string serie) =>
            await _context.Incidents.Include(i => i.Equipo)
                .Where(i => i.Equipo.Serie == serie)
                .ToListAsync();

        public async Task UpdateAsync(Incidents incident)
        {
            _context.Incidents.Update(incident);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Incidents>> SearchIncidentsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Incidents>();

            var search = searchTerm.ToLower().Trim();

            return await _context.Incidents
                .Include(i => i.Equipo)
                .Include(i => i.IncidentType)
                .Where(i =>
                    i.Id.ToString().Contains(search) ||
                    i.Titulo.ToLower().Contains(search) ||
                    (i.Detalle != null && i.Detalle.ToLower().Contains(search)) ||
                    i.FechaIncidencia.ToString().Contains(search) ||
                    (i.Equipo.Serie != null && i.Equipo.Serie.ToLower().Contains(search)) ||
                    (i.Equipo.Hostname != null && i.Equipo.Hostname.ToLower().Contains(search)) ||
                    i.IncidentType.NameIncidents.ToLower().Contains(search)
                )
                .OrderByDescending(i => i.FechaIncidencia)
                .Take(10)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Incidents> incidents, int totalCount)> GetAllIncidentsPagedAsync(int page, int pageSize)
        {
            var totalCount = await _context.Incidents.CountAsync();

            var incidents = await _context.Incidents
                .Include(i => i.Equipo)
                .Include(i => i.IncidentType)
                .OrderByDescending(i => i.FechaIncidencia)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (incidents, totalCount);
        }

        public async Task<bool> UpdateIncidentStatusAsync(long id, int estado)
        {
            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null)
                return false;

            incident.Estado = estado;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

