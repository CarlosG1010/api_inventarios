using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IDispositivoRepository
    {
        Task<IEnumerable<Dispositivo>> GetAllAsync();
        Task<Dispositivo?> GetByIdAsync(long id);
        Task<Dispositivo> InsertAsync(Dispositivo dispositivo);
        Task<Dispositivo> UpdateAsync(Dispositivo dispositivo);
        Task<bool> DeleteAsync(long id);
        Task<Dispositivo?> CambiarEstadoAsync(long id, int nuevoEstado);
    }
}
