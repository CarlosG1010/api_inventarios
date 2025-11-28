using Api_arquitectura.Entity;

namespace Api_arquitectura.Services
{
    public interface IUsuarioService
    {
        Task InsertAsync(Usuario usuario);
        Task UpdateAsync(Usuario usuario);
        Task<Usuario?> FindByIdAsync(long id);
        Task<IEnumerable<Usuario>> FindAllAsync();
        Task<IEnumerable<Usuario>> BuscarPorNombresAsync(string nombres);
        Task<IEnumerable<Usuario>> ListAllUsersDescAsync();
        Task<byte[]> ExportAllUsersToExcelAsync();
        Task<Usuario> CambiarEstadoAsync(long id, int nuevoEstado);
        Task<IEnumerable<Usuario>> ListarPorEmpresaYEstadoAsync(long empresaId, int estado);
        
    }
}

