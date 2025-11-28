using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;

namespace Api_arquitectura.Services
{
    public class CargoService : ICargoService
    {
        private readonly ICargoRepository _cargoRepository;

        public CargoService(ICargoRepository cargoRepository)
        {
            _cargoRepository = cargoRepository;
        }

        public async Task InsertAsync(Cargo cargo)
        {
            await _cargoRepository.InsertAsync(cargo);
        }

        public async Task UpdateAsync(Cargo cargo)
        {
            await _cargoRepository.UpdateAsync(cargo);
        }

        public async Task<IEnumerable<Cargo>> FindAllAsync()
        {
            return await _cargoRepository.GetAllAsync();
        }

        public async Task<Cargo?> FindByIdAsync(long id)
        {
            return await _cargoRepository.GetByIdAsync(id);
        }

        public async Task<List<Cargo>> AutocompleteCargoNameAsync(string keyword)
        {
            return await _cargoRepository.SearchByNameAsync(keyword);
        }

        public async Task<Cargo> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var marca = await _cargoRepository.GetByIdAsync(id);
            if (marca != null)
            {
                marca.Estado = nuevoEstado;
                return await _cargoRepository.UpdateAsync(marca);
            }
            else
            {
                throw new Exception($"Cargo con ID {id} no encontrada.");
            }
        }
    }
}

