using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Equivale a findById en Java
        public async Task<Usuario?> GetByIdAsync(long id)
        {
            return await _context.Usuarios
                .Include(u => u.Empresa)    // JOIN con Empresa
                .Include(u => u.Cargo)     // JOIN con Cargo
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // Equivale a findAll en Java
        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Empresa)
                .Include(u => u.Cargo)
                .ToListAsync();
        }

        // Equivale a save (insert) en Java
        public async Task<Usuario> InsertAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        // Equivale a save (update) en Java
        public async Task<Usuario> UpdateAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        // Equivale a tu Query con LIKE %:nombres%
        public async Task<IEnumerable<Usuario>> FindByNombresContainingAsync(string nombres)
        {
            return await _context.Usuarios
                .Where(u => u.Nombres.Contains(nombres))  // Equivale a LIKE %nombres%
                .Include(u => u.Empresa)
                .Include(u => u.Cargo)
                .ToListAsync();
        }

        // Equivale a tu Query con JOIN FETCH
        public async Task<IEnumerable<Usuario>> FindUsuarioWithEmpresaAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Empresa)
                .Include(u => u.Cargo)
                .Where(u => u.Estado == 1)  // Solo activos
                .ToListAsync();
        }

        // Equivale a findAll(Sort.by(Sort.Direction.DESC, "id"))
        public async Task<IEnumerable<Usuario>> GetAllDescendingAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Empresa)
                .Include(u => u.Cargo)
                .OrderByDescending(u => u.Id)  // ORDER BY id DESC
                .ToListAsync();
        }

        public Task<IEnumerable<Usuario>> FindByEmpresaIdAndEstadoAsync(long empresaId, int estado)
        {
            throw new NotImplementedException();
        }
    }
}