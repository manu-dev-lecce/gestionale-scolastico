using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services.IServices
{
    public interface IAulaService
    {
        Task<List<AulaDto>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default);
        Task<AulaDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<AulaDto>> GetByCapienzaAsync(int capienzaMinima, CancellationToken cancellationToken = default);
        Task<AulaDto> CreateAsync(AulaDto aula, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, AulaDto aula, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
