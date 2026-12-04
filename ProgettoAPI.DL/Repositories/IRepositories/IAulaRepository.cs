using ProgettoAPI.DL.Models;

namespace ProgettoAPI.DL.Repositories.IRepositories
{
    public interface IAulaRepository
    {
        Task<List<Aula>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default);
        Task<Aula?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<Aula>> GetByCapienzaAsync(int capienzaMinima, CancellationToken cancellationToken = default);
        Task<Aula> CreateAsync(Aula aula, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Aula aula, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
