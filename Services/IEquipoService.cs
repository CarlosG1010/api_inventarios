
using Api_arquitectura.Data.Dto;


namespace Api_arquitectura.Services
{
    public interface IEquipoService
    {
        Task<IEnumerable<EquipoResponseDto>> GetAllEquiposAsync();
        Task<EquipoResponseDto?> GetEquipoByIdAsync(long id); 
        Task<EquipoResponseDto> CreateEquipoAsync(EquipoDTO createEquipoDto); 
        Task<EquipoResponseDto?> UpdateEquipoAsync(long id, UpdateEquipoDto updateEquipoDto); 
        Task<bool> DeleteEquipoAsync(long id);
        Task<IEnumerable<EquipoAutocompleteDto>> GetEquiposDisponiblesAsync(string? query = null);
        Task<byte[]> GenerateEquiposExcelAsync();
        Task<byte[]> GenerateBarcodeAsync(string serie);
        Task<IEnumerable<EquipoResponseDto>> ListarEquiposPorEmpresaYEstadoAsync(long empresaId, int estado);
        Task<EquiposPaginadosResponseDto> GetEquiposPaginadosAsync(int pageNumber, int pageSize);
        Task<EquipoDetalleCompletoDto?> GetDetalleCompletoAsync(long equipoId);
    }
}