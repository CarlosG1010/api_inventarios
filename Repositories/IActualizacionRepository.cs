using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IActualizacionRepository
    {
        Task<Actualizacion> AddAsync(Actualizacion actualizacion);
        Task<Actualizacion?> GetByIdAsync(long id);
        Task UpdateAsync(Actualizacion actualizacion);
        Task<IEnumerable<Actualizacion>> GetAllDescendingAsync();
        Task<IEnumerable<Actualizacion>> GetByEquipoSerieAsync(string serie);
    }
}
