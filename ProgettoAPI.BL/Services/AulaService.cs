using ProgettoAPI.BL.Mappers;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.DL.Repositories.IRepositories;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services
{
    public class AulaService : IAulaService
    {
        private readonly IAulaRepository _aulaRepository;

        public AulaService(IAulaRepository aulaRepository)
        {
            _aulaRepository = aulaRepository;
        }

        public async Task<List<AulaDto>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
        {
            var aule = await _aulaRepository.GetAllAsync(includeDeleted, cancellationToken);
            return aule.Select(a => a.ToDto()).ToList();
        }

        public async Task<AulaDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var aula = await _aulaRepository.GetByIdAsync(id, cancellationToken);
            return aula?.ToDto();
        }

        public async Task<List<AulaDto>> GetByCapienzaAsync(int capienzaMinima, CancellationToken cancellationToken = default)
        {
            if (capienzaMinima < 0)
            {
                throw new ArgumentException("La capienza minima non può essere negativa.", nameof(capienzaMinima));
            }

            var aule = await _aulaRepository.GetByCapienzaAsync(capienzaMinima, cancellationToken);
            return aule.Select(a => a.ToDto()).ToList();
        }

        public async Task<AulaDto> CreateAsync(AulaDto aula, CancellationToken cancellationToken = default)
        {
            var entity = aula.ToEntity();
            entity.Id = 0;
            entity.IsEliminato = false;

            var created = await _aulaRepository.CreateAsync(entity, cancellationToken);
            return created.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, AulaDto aula, CancellationToken cancellationToken = default)
        {
            var entity = aula.ToEntity();
            entity.Id = id;

            return await _aulaRepository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _aulaRepository.SoftDeleteAsync(id, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _aulaRepository.DeleteAsync(id, cancellationToken);
        }
    }
}
