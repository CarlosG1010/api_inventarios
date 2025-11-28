using Api_arquitectura.Entity;

namespace Api_arquitectura.Services
{
    public interface IMarcaService
    {
        Task InsertAsync(Marcas marcas);
        Task UpdateAsync(Marcas marcas);
        Task<Marcas?> FindByIdAsync(long id);
        Task<IEnumerable<Marcas>> FindAllAsync();
        Task<Marcas> CambiarEstadoAsync(long id, int nuevoEstado);
        
    }
}
