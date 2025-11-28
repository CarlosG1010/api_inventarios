using Api_arquitectura.Entity;

namespace Api_arquitectura.Services
{
    public interface ICargoService
    {
        Task InsertAsync(Cargo cargo);
        Task UpdateAsync(Cargo cargo);
        Task<IEnumerable<Cargo>> FindAllAsync();
        Task<Cargo?> FindByIdAsync(long id);
        Task<List<Cargo>> AutocompleteCargoNameAsync(string query);
        Task<Cargo> CambiarEstadoAsync(long id, int nuevoEstado);
    }
}
