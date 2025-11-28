using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IAsignacionRepository
    {
        Task<IEnumerable<Asignacion>> FindAllAsync();
        Task<IEnumerable<Asignacion>> FindByEstadoAsync(int estado);
        Task<Asignacion?> FindByIdAsync(long id);
        Task<Asignacion> InsertAsync(Asignacion asignacion);
        Task<Asignacion> UpdateAsync(Asignacion asignacion);
        Task DeleteAsync(long id);
        Task<bool> EquipoTieneAsignacionVigenteAsync(long equipoId, long? asignacionIdExcluir = null);
        Task<Asignacion?> CambiarEstadoAsync(long id, int nuevoEstado);
        Task<bool> ExistsCodeAsync(string code, long? excludeId = null);
        Task<List<Asignacion>> GetAsignacionesByUsuarioIdAsync(long usuarioId);
        Task<Usuario?> GetUsuarioByIdAsync(long usuarioId);
        Task<Asignacion?> ObtenerAsignacionVigenteDelEquipoAsync(long equipoId, long? asignacionIdExcluir = null);
        Task<Asignacion?> CerrarAsignacionAsync(long id);  // ✅ DEBE ESTAR AQUÍ


    }
}
