using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByIdAsync(long id);
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario> InsertAsync(Usuario usuario);
        Task<Usuario> UpdateAsync(Usuario usuario);
        Task<IEnumerable<Usuario>> FindByNombresContainingAsync(string nombres);
        Task<IEnumerable<Usuario>> FindUsuarioWithEmpresaAsync();
        Task<IEnumerable<Usuario>> GetAllDescendingAsync();
        Task<IEnumerable<Usuario>> FindByEmpresaIdAndEstadoAsync(long empresaId, int estado);
    }
}
