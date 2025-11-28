using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class CargoRepository : ICargoRepository
    {
        private readonly ApplicationDbContext _context;

        public CargoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cargo>> GetAllAsync()
        {
            return await _context.Cargos.ToListAsync();
        }

        public async Task<Cargo?> GetByIdAsync(long id)
        {
            return await _context.Cargos.FindAsync(id);
        }

        public async Task<Cargo> InsertAsync(Cargo cargo)
        {
            cargo.FCreate = DateTime.Now;
            if (cargo.Estado == 0)
            {
                cargo.Estado = 1;
            }
            _context.Cargos.Add(cargo);
            await _context.SaveChangesAsync();
            return cargo;
        }

        public async Task<Cargo> UpdateAsync(Cargo cargo)
        {
            _context.Entry(cargo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return cargo;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var cargo = await _context.Cargos.FindAsync(id);
            if (cargo != null)
            {
                _context.Cargos.Remove(cargo);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Cargo>> SearchByNameAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Cargo>();
            }

            // Normalizar el keyword
            keyword = keyword.Trim().ToUpper();

            // Búsqueda case-insensitive
            return await _context.Cargos
                .Where(c => c.Estado == 1 && c.name_cargo.ToUpper().Contains(keyword))
                .OrderBy(c => c.name_cargo)
                .Take(50)
                .ToListAsync();
        }

        public async Task<Cargo?> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var cargo = await GetByIdAsync(id);
            if (cargo == null) return null;
            cargo.Estado = nuevoEstado;
            await _context.SaveChangesAsync();
            return cargo;
        }
    }
}