using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class MarcaRepository : IMarcaRespository
    {
        private readonly ApplicationDbContext _context;

        public MarcaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Marcas>> GetAllAsync()
        {
            return await _context.Marcas.ToListAsync();
        }

        public async Task<Marcas?> GetByIdAsync(long id)
        {
            return await _context.Marcas.FindAsync(id);
        }

        public async Task<Marcas> CreateAsync(Marcas marca)
        {
            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();
            return marca;
        }

        public async Task<Marcas> UpdateAsync(Marcas marca)
        {
            _context.Marcas.Update(marca);
            await _context.SaveChangesAsync();
            return marca;
        }

        public async Task<bool> ExistsAsync(long id)
        {
            return await _context.Marcas.AnyAsync(m => m.Id == id);
        }

        public async Task<Marcas?> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var marca = await GetByIdAsync(id);
            if (marca == null) return null;
            marca.Estado = nuevoEstado;
            await _context.SaveChangesAsync();
            return marca;
        } 
    }
}