using ApiInfraestructura.Repositories;

namespace ApiInfraestructura.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaRepository _repository;

        public EmpresaService(IEmpresaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Empresa>> FindAllAsync()
            => await _repository.FindAllAsync();

        public async Task<Empresa?> FindByIdAsync(long id)
            => await _repository.FindByIdAsync(id);

        public async Task<Empresa> InsertAsync(Empresa empresa)
            => await _repository.InsertAsync(empresa);

        public async Task<Empresa> UpdateAsync(Empresa empresa)
            => await _repository.UpdateAsync(empresa);

        public async Task DeleteAsync(long id) 
            => await _repository.DeleteAsync(id);

        public async Task<List<object>> CountEquiposByEmpresaAsync()
            => await _repository.CountEquiposByEmpresaAsync();

        public async Task<Empresa> CambiarEstadoAsync(long id, int nuevoEstado)
            => await _repository.CambiarEstadoAsync(id, nuevoEstado);
    }
}