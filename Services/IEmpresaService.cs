namespace ApiInfraestructura.Services
{
    public interface IEmpresaService
    {
        Task<IEnumerable<Empresa>> FindAllAsync();
        Task<Empresa?> FindByIdAsync(long id);
        Task<Empresa> InsertAsync(Empresa empresa);
        Task<Empresa> UpdateAsync(Empresa empresa);
        Task DeleteAsync(long id); // ← AGREGAR ESTA LÍNEA
        Task<List<object>> CountEquiposByEmpresaAsync();
        Task<Empresa> CambiarEstadoAsync(long id, int nuevoEstado);
    }
}
