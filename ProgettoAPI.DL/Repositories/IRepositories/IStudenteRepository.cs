using ProgettoAPI.DL.Models;

namespace ProgettoAPI.DL.Repositories.IRepositories
{
    public interface IStudenteRepository
    {
        Task<List<Studente>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Studente?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<Studente>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<List<Studente>> GetByAulaAsync(int idAula, CancellationToken cancellationToken = default);
        Task<List<Studente>> GetByAnnoAsync(int anno, CancellationToken cancellationToken = default);
        Task<Studente> CreateAsync(Studente studente, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Studente studente, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
