using Api_arquitectura.Entity;

namespace Api_arquitectura.Services
{
    public interface IDispositivoService
    {
        Task<IEnumerable<Dispositivo>> GetAllDispositivosAsync();
        Task<Dispositivo?> GetDispositivoByIdAsync(long id);
        Task<Dispositivo> InsertDispositivoAsync(Dispositivo dispositivo);
        Task<Dispositivo> UpdateDispositivoAsync(long id, Dispositivo dispositivo);
        Task<Dispositivo?> CambiarEstadoDispositivoAsync(long id, int nuevoEstado);
    }
}
