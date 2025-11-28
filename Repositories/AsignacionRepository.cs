using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class AsignacionRepository : IAsignacionRepository
    {
        private readonly ApplicationDbContext _context;

        public AsignacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Asignacion>> FindAllAsync()
        {
            return await _context.Asignaciones
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Dispositivo)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Marcas)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Empresa)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u!.Empresa)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u!.Cargo)
                .OrderByDescending(a => a.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Asignacion>> FindByEstadoAsync(int estado)
        {
            return await _context.Asignaciones
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Dispositivo)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Marcas)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Empresa)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u!.Empresa)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u!.Cargo)
                .Where(a => a.StPrestamo == estado)
                .OrderByDescending(a => a.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Asignacion?> FindByIdAsync(long id)
        {
            return await _context.Asignaciones
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Dispositivo)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Marcas)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Empresa)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u!.Empresa)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u!.Cargo)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Asignacion> InsertAsync(Asignacion asignacion)
        {
            _context.Asignaciones.Add(asignacion);
            await _context.SaveChangesAsync();

            _context.Entry(asignacion).State = EntityState.Detached;

            return await FindByIdAsync(asignacion.Id) ?? asignacion;
        }

        public async Task<Asignacion> UpdateAsync(Asignacion asignacion)
        {
            var existing = await _context.Asignaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == asignacion.Id);

            if (existing == null)
            {
                throw new InvalidOperationException("La asignación no existe.");
            }

            _context.Asignaciones.Update(asignacion);
            await _context.SaveChangesAsync();

            _context.Entry(asignacion).State = EntityState.Detached;

            return await FindByIdAsync(asignacion.Id) ?? asignacion;
        }

        public async Task DeleteAsync(long id)
        {
            var asignacion = await _context.Asignaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asignacion != null)
            {
                _context.Asignaciones.Remove(asignacion);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> EquipoTieneAsignacionVigenteAsync(long equipoId, long? asignacionIdExcluir = null)
        {
            var query = _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.EquipoId == equipoId && a.StPrestamo == 1);

            if (asignacionIdExcluir.HasValue)
            {
                query = query.Where(a => a.Id != asignacionIdExcluir.Value);
            }

            return await query.AnyAsync();
        }

        // ✅ CASO 1: Método NUEVO que devuelve la asignación vigente con su código
        public async Task<Asignacion?> ObtenerAsignacionVigenteDelEquipoAsync(long equipoId, long? asignacionIdExcluir = null)
        {
            var query = _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.EquipoId == equipoId && a.StPrestamo == 1);

            if (asignacionIdExcluir.HasValue)
            {
                query = query.Where(a => a.Id != asignacionIdExcluir.Value);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<Asignacion?> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var asignacion = await _context.Asignaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asignacion == null) return null;

            asignacion.StPrestamo = nuevoEstado;

            if (nuevoEstado == 0)
            {
                asignacion.FDevolucion = DateTime.Now.Date;
            }
            else if (nuevoEstado == 1)
            {
                asignacion.FDevolucion = null;
            }

            _context.Asignaciones.Update(asignacion);
            await _context.SaveChangesAsync();

            _context.Entry(asignacion).State = EntityState.Detached;

            return await FindByIdAsync(id);
        }

        // ✅ CASO 2: Método NUEVO para cerrar asignación (cambiar a estado 0 y agregar fecha)
        public async Task<Asignacion?> CerrarAsignacionAsync(long id)
        {
            var asignacion = await _context.Asignaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asignacion == null) return null;

            // Cambiar estado a cerrado (0)
            asignacion.StPrestamo = 0;
            // Establecer fecha de devolución actual
            asignacion.FDevolucion = DateTime.Now.Date;

            _context.Asignaciones.Update(asignacion);
            await _context.SaveChangesAsync();

            _context.Entry(asignacion).State = EntityState.Detached;

            return await FindByIdAsync(id);
        }

        public async Task<bool> ExistsCodeAsync(string code, long? excludeId = null)
        {
            var query = _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.CodeAsigned == code);

            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<List<Asignacion>> GetAsignacionesByUsuarioIdAsync(long usuarioId)
        {
            return await _context.Asignaciones
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Marcas)
                .Include(a => a.Equipo)
                    .ThenInclude(e => e!.Dispositivo)
                .Where(a => a.UsuarioId == usuarioId)
                .OrderByDescending(a => a.FPrestamo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(long usuarioId)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == usuarioId);
        }
    }
}