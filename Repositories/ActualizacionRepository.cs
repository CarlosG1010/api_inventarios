using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class ActualizacionRepository : IActualizacionRepository
    {
        private readonly ApplicationDbContext _context;

        public ActualizacionRepository(ApplicationDbContext context) => _context = context;

        public async Task<Actualizacion> AddAsync(Actualizacion actualizacion)
        {
            _context.Actualizacion.Add(actualizacion);
            await _context.SaveChangesAsync();
            return actualizacion;
        }

        public Task<Actualizacion?> GetByIdAsync(long id) =>
            _context.Actualizacion
                .Include(a => a.Equipo)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task UpdateAsync(Actualizacion actualizacion)
        {
            _context.Actualizacion.Update(actualizacion);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Actualizacion>> GetAllDescendingAsync() =>
            await _context.Actualizacion
                .Include(a => a.Equipo)
                .OrderByDescending(a => a.FCompra)
                .ToListAsync();

        public async Task<IEnumerable<Actualizacion>> GetByEquipoSerieAsync(string serie) =>
            await _context.Actualizacion
                .Include(a => a.Equipo)
                .Where(a => a.Equipo.Serie == serie)
                .OrderByDescending(a => a.FCompra)
                .ToListAsync();
    }
}