using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface ICargoRepository
    {
        Task<IEnumerable<Cargo>> GetAllAsync();
        Task<Cargo?> GetByIdAsync(long id);
        Task<Cargo> InsertAsync(Cargo cargo);
        Task<Cargo> UpdateAsync(Cargo cargo);
        Task<bool> DeleteAsync(long id);
        Task<List<Cargo>> SearchByNameAsync(string keyword);
        Task<Cargo?> CambiarEstadoAsync(long id, int nuevoEstado);
    }
}
