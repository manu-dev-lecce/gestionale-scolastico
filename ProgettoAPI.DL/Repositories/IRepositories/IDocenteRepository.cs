using ProgettoAPI.DL.Models;

namespace ProgettoAPI.DL.Repositories.IRepositories
{
    public interface IDocenteRepository
    {
        Task<List<Docente>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Docente?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<Docente>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<List<Docente>> GetByAnzianitaAsync(int anzianitaMinima, CancellationToken cancellationToken = default);
        Task<Docente> CreateAsync(Docente docente, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Docente docente, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
