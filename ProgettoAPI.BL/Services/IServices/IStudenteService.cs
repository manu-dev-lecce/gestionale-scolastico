using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services.IServices
{
    public interface IStudenteService
    {
        Task<List<StudenteDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<StudenteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<StudenteDto>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<List<StudenteDto>> GetByAulaAsync(int idAula, CancellationToken cancellationToken = default);
        Task<List<StudenteDto>> GetByAnnoAsync(int anno, CancellationToken cancellationToken = default);
        Task<StudenteDto> CreateAsync(StudenteDto studente, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, StudenteDto studente, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
