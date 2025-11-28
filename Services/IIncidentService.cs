using Api_arquitectura.DTO;
using Api_arquitectura.Entity;

namespace Api_arquitectura.Services
{
    public interface IIncidentService
    {
        Task<Incidents> CreateAsync(IncidentCreateDto dto, string uploadPath);
        Task<Incidents?> GetByIdAsync(long id);
        Task<IEnumerable<Incidents>> GetByEquipoSerieAsync(string serie);
        Task<Incidents?> UpdateAsync(long id, IncidentUpdateDto dto, string uploadPath);
        Task<IEnumerable<Incidents>> SearchIncidentsAsync(string searchTerm);
        Task<PagedResult<Incidents>> GetAllIncidentsPagedAsync(int page, int pageSize);
        Task<bool> UpdateIncidentStatusAsync(long id, int estado);

        public class PagedResult<T>
        {
            public IEnumerable<T> Data { get; set; }
            public int TotalCount { get; set; }
            public int Page { get; set; }
            public int PageSize { get; set; }
            public int TotalPages { get; set; }

            public PagedResult(IEnumerable<T> data, int totalCount, int page, int pageSize)
            {
                Data = data;
                TotalCount = totalCount;
                Page = page;
                PageSize = pageSize;
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            }
        }
    }
}
