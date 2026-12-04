using ProgettoAPI.BL.Mappers;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.DL.Repositories.IRepositories;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services
{
    public class DocenteService : IDocenteService
    {
        private readonly IDocenteRepository _docenteRepository;

        public DocenteService(IDocenteRepository docenteRepository)
        {
            _docenteRepository = docenteRepository;
        }

        public async Task<List<DocenteDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var docenti = await _docenteRepository.GetAllAsync(cancellationToken);
            return docenti.Select(d => d.ToDto()).ToList();
        }

        public async Task<DocenteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var docente = await _docenteRepository.GetByIdAsync(id, cancellationToken);
            return docente?.ToDto();
        }

        public async Task<List<DocenteDto>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<DocenteDto>();
            }

            var docenti = await _docenteRepository.GetByNameAsync(name, cancellationToken);
            return docenti.Select(d => d.ToDto()).ToList();
        }

        public async Task<List<DocenteDto>> GetByAnzianitaAsync(int anzianitaMinima, CancellationToken cancellationToken = default)
        {
            if (anzianitaMinima < 0)
            {
                throw new ArgumentException("L'anzianità minima non può essere negativa.", nameof(anzianitaMinima));
            }

            var docenti = await _docenteRepository.GetByAnzianitaAsync(anzianitaMinima, cancellationToken);
            return docenti.Select(d => d.ToDto()).ToList();
        }

        public async Task<DocenteDto> CreateAsync(DocenteDto docente, CancellationToken cancellationToken = default)
        {
            var entity = docente.ToEntity();
            entity.Id = 0;

            var created = await _docenteRepository.CreateAsync(entity, cancellationToken);
            return created.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, DocenteDto docente, CancellationToken cancellationToken = default)
        {
            var entity = docente.ToEntity();
            entity.Id = id;

            return await _docenteRepository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _docenteRepository.DeleteAsync(id, cancellationToken);
        }
    }
}
