using ProgettoAPI.BL.Mappers;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.DL.Repositories.IRepositories;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services
{
    public class StudenteService : IStudenteService
    {
        private readonly IStudenteRepository _studenteRepository;
        private readonly IAulaRepository _aulaRepository;

        public StudenteService(
            IStudenteRepository studenteRepository,
            IAulaRepository aulaRepository)
        {
            _studenteRepository = studenteRepository;
            _aulaRepository = aulaRepository;
        }

        public async Task<List<StudenteDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var studenti = await _studenteRepository.GetAllAsync(cancellationToken);
            return studenti.Select(s => s.ToDto()).ToList();
        }

        public async Task<StudenteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var studente = await _studenteRepository.GetByIdAsync(id, cancellationToken);
            return studente?.ToDto();
        }

        public async Task<List<StudenteDto>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<StudenteDto>();
            }

            var studenti = await _studenteRepository.GetByNameAsync(name, cancellationToken);
            return studenti.Select(s => s.ToDto()).ToList();
        }

        public async Task<List<StudenteDto>> GetByAulaAsync(int idAula, CancellationToken cancellationToken = default)
        {
            var studenti = await _studenteRepository.GetByAulaAsync(idAula, cancellationToken);
            return studenti.Select(s => s.ToDto()).ToList();
        }

        public async Task<List<StudenteDto>> GetByAnnoAsync(int anno, CancellationToken cancellationToken = default)
        {
            if (anno is < 1 or > 5)
            {
                throw new ArgumentException("L'anno scolastico deve essere compreso tra 1 e 5.", nameof(anno));
            }

            var studenti = await _studenteRepository.GetByAnnoAsync(anno, cancellationToken);
            return studenti.Select(s => s.ToDto()).ToList();
        }

        public async Task<StudenteDto> CreateAsync(StudenteDto studente, CancellationToken cancellationToken = default)
        {
            await EnsureAulaExistsAsync(studente.FkAula, cancellationToken);

            var entity = studente.ToEntity();
            entity.Id = 0;

            var created = await _studenteRepository.CreateAsync(entity, cancellationToken);
            return created.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, StudenteDto studente, CancellationToken cancellationToken = default)
        {
            await EnsureAulaExistsAsync(studente.FkAula, cancellationToken);

            var entity = studente.ToEntity();
            entity.Id = id;

            return await _studenteRepository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _studenteRepository.DeleteAsync(id, cancellationToken);
        }

        private async Task EnsureAulaExistsAsync(int? fkAula, CancellationToken cancellationToken)
        {
            if (!fkAula.HasValue)
            {
                return;
            }

            var aula = await _aulaRepository.GetByIdAsync(fkAula.Value, cancellationToken);
            if (aula is null)
            {
                throw new KeyNotFoundException($"Aula con id {fkAula.Value} non trovata.");
            }
        }
    }
}
