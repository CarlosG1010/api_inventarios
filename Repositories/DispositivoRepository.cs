using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class DispositivoRepository : IDispositivoRepository
    {
        private readonly ApplicationDbContext _context;

        public DispositivoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Dispositivo>> GetAllAsync()
        {
            return await _context.Dispositivos
                .OrderBy(d => d.NomDispositivo)
                .ToListAsync();
        }

        public async Task<Dispositivo?> GetByIdAsync(long id)
        {
            return await _context.Dispositivos
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Dispositivo> InsertAsync(Dispositivo dispositivo)
        {
            _context.Dispositivos.Add(dispositivo);
            await _context.SaveChangesAsync();
            return dispositivo;
        }

        public async Task<Dispositivo> UpdateAsync(Dispositivo dispositivo)
        {
            _context.Entry(dispositivo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return dispositivo;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var dispositivo = await GetByIdAsync(id);
            if (dispositivo != null)
            {
                _context.Dispositivos.Remove(dispositivo);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Dispositivo?> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var dispositivo = await GetByIdAsync(id);
            if (dispositivo != null)
            {
                dispositivo.EstadoDp = nuevoEstado;
                await _context.SaveChangesAsync();
                return dispositivo;
            }
            return null;
        }
    }
}