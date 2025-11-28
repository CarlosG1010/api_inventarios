using Api_arquitectura.Entity;

namespace Api_arquitectura.Repositories
{
    public interface IEquipoRepository
    {
        Task<IEnumerable<Equipo>> GetAllAsync();
        Task<Equipo?> GetByIdAsync(long id);
        Task<Equipo> CreateAsync(Equipo equipo);
        Task<Equipo> UpdateAsync(Equipo equipo);
        Task<bool> DeleteAsync(long id);
        Task<bool> ExistsAsync(long id);
        Task<IEnumerable<Equipo>> GetEquiposDisponiblesAsync(string? query = null);
        Task ActualizarEstadoAsync(long equipoId, int nuevoEstado);
        Task<IEnumerable<Equipo>> GetEquiposFiltradosAsync(long empresaId, int estado);
        Task<(IEnumerable<Equipo> Equipos, int TotalCount)> GetEquiposPaginadosAsync(int pageNumber, int pageSize);
        Task<Equipo?> GetDetalleCompletoAsync(long equipoId);
        Task<Asignacion?> GetAsignacionVigenteAsync(long equipoId);
    }
}
