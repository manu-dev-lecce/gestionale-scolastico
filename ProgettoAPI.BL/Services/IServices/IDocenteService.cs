using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services.IServices
{
    public interface IDocenteService
    {
        Task<List<DocenteDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DocenteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<DocenteDto>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<List<DocenteDto>> GetByAnzianitaAsync(int anzianitaMinima, CancellationToken cancellationToken = default);
        Task<DocenteDto> CreateAsync(DocenteDto docente, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, DocenteDto docente, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
