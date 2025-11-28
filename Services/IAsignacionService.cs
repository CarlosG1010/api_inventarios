using Api_arquitectura.Data.Dto;
using Api_arquitectura.Entity;

namespace Api_arquitectura.Services
{
    public interface IAsignacionService
    {
        Task<IEnumerable<Asignacion>> FindAllAsync();
        Task<IEnumerable<Asignacion>> FindByEstadoAsync(int estado);
        Task<Asignacion?> FindByIdAsync(long id);
        Task<Asignacion> InsertAsync(Asignacion asignacion);
        Task<Asignacion> UpdateAsync(Asignacion asignacion);
        Task DeleteAsync(long id);
        Task<Asignacion?> CambiarEstadoAsync(long id, int nuevoEstado);
        Task<byte[]> GeneratePdfAsync(long id);
        Task<AsignacionesUsuarioResponseDTO?> GetAsignacionesByUsuarioIdAsync(long usuarioId);
        Task<Asignacion?> CerrarAsignacionAsync(long id);  
    }
}
