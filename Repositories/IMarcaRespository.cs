using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IMarcaRespository
    {
        Task<IEnumerable<Marcas>> GetAllAsync();
        Task<Marcas?> GetByIdAsync(long id);
        Task<Marcas> CreateAsync(Marcas marca);
        Task<Marcas> UpdateAsync(Marcas marca);
        Task<bool> ExistsAsync(long id);

        Task<Marcas?> CambiarEstadoAsync(long id, int nuevoEstado);
    }
}
