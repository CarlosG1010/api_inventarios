using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;

namespace Api_arquitectura.Services
{
    public class DispositivoService : IDispositivoService
    {
        private readonly IDispositivoRepository _dispositivoRepository;

        public DispositivoService(IDispositivoRepository dispositivoRepository)
        {
            _dispositivoRepository = dispositivoRepository;
        }

        public async Task<IEnumerable<Dispositivo>> GetAllDispositivosAsync()
        {
            return await _dispositivoRepository.GetAllAsync();
        }

        public async Task<Dispositivo?> GetDispositivoByIdAsync(long id)
        {
            return await _dispositivoRepository.GetByIdAsync(id);
        }

        public async Task<Dispositivo> InsertDispositivoAsync(Dispositivo dispositivo)
        {
            if (dispositivo == null)
                throw new ArgumentNullException(nameof(dispositivo));

            return await _dispositivoRepository.InsertAsync(dispositivo);
        }

        public async Task<Dispositivo> UpdateDispositivoAsync(long id, Dispositivo newDispositivo)
        {
            var existingDispositivo = await _dispositivoRepository.GetByIdAsync(id);
            if (existingDispositivo == null)
                throw new KeyNotFoundException($"Dispositivo con ID {id} no encontrado.");

            existingDispositivo.NomDispositivo = newDispositivo.NomDispositivo;
            existingDispositivo.EstadoDp = newDispositivo.EstadoDp;

            return await _dispositivoRepository.UpdateAsync(existingDispositivo);
        }

        public async Task<Dispositivo?> CambiarEstadoDispositivoAsync(long id, int nuevoEstado)
        {
            var dispositivo = await _dispositivoRepository.CambiarEstadoAsync(id, nuevoEstado);
            if (dispositivo == null)
                throw new KeyNotFoundException($"Dispositivo con ID {id} no encontrado.");

            return dispositivo;
        }
    }
}