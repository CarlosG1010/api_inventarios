using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace ApiInfraestructura.Repositories
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly ApplicationDbContext _context;

        public EmpresaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Empresa>> FindAllAsync()
        {
            return await _context.Empresas.ToListAsync();
        }

        public async Task<Empresa?> FindByIdAsync(long id)
        {
            return await _context.Empresas.FindAsync(id);
        }

        public async Task<Empresa> InsertAsync(Empresa empresa)
        {
            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();
            return empresa;
        }

        public async Task<Empresa> UpdateAsync(Empresa empresa)
        {
            _context.Empresas.Update(empresa);
            await _context.SaveChangesAsync();
            return empresa;
        }

        public async Task DeleteAsync(long id)
        {
            var empresa = await FindByIdAsync(id);
            if (empresa != null)
            {
                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<object>> CountEquiposByEmpresaAsync()
        {
            var result = await _context.Empresas
                .GroupJoin(
                    _context.Equipos,
                    e => e.Id,
                    eq => eq.EmpresaId,
                    (empresa, equipos) => new { empresa.NomEmpresa, EquipoCount = equipos.Count() }
                )
                .Select(x => new { x.NomEmpresa, x.EquipoCount })
                .ToListAsync<object>();

            return result;
        }

        public async Task<Empresa?> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var empresa = await FindByIdAsync(id);
            if (empresa == null) return null;
            empresa.StEmpresa = nuevoEstado;
            await _context.SaveChangesAsync();
            return empresa;
        }
    }
}