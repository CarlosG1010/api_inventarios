using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;

namespace Api_arquitectura.Services
{
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRespository _repository;

        public MarcaService(IMarcaRespository repository)
        {
            _repository = repository;
        }

        public async Task InsertAsync(Marcas marcas)
        {
            await _repository.CreateAsync(marcas);
        }

        public async Task UpdateAsync(Marcas marcas)
        {
            await _repository.UpdateAsync(marcas);
        }

        public async Task<Marcas?> FindByIdAsync(long id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Marcas>> FindAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Marcas> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            var marca = await _repository.GetByIdAsync(id);
            if (marca != null)
            {
                marca.Estado = nuevoEstado;
                return await _repository.UpdateAsync(marca);
            }
            else
            {
                throw new Exception($"Marca con ID {id} no encontrada.");
            }
        }
    }
}