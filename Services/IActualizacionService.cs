using Api_arquitectura.Data.Dto;

namespace Api_arquitectura.Services
{
    public interface IActualizacionService
    {
        Task<ActualizacionResponseDto> CreateAsync(ActualizacionCreateDto dto, string uploadPath);
        Task<ActualizacionResponseDto?> UpdateAsync(long id, ActualizacionUpdateDto dto, string uploadPath);
        Task<ActualizacionResponseDto?> GetByIdAsync(long id);
        Task<IEnumerable<ActualizacionResponseDto>> GetAllDescendingAsync();
        Task<IEnumerable<ActualizacionResponseDto>> GetByEquipoSerieAsync(string serie);
    }
}
