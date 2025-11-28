namespace ApiInfraestructura.Repositories
{
    public interface IEmpresaRepository
    {
        Task<IEnumerable<Empresa>> FindAllAsync();
        Task<Empresa?> FindByIdAsync(long id);
        Task<Empresa> InsertAsync(Empresa empresa);
        Task<Empresa> UpdateAsync(Empresa empresa);
        Task DeleteAsync(long id);
        Task<List<object>> CountEquiposByEmpresaAsync();
        Task<Empresa?> CambiarEstadoAsync(long id, int nuevoEstado);

    }
}