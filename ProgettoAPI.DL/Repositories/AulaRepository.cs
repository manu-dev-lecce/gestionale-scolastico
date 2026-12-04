using Microsoft.EntityFrameworkCore;
using ProgettoAPI.DL.Data;
using ProgettoAPI.DL.Models;
using ProgettoAPI.DL.Repositories.IRepositories;

namespace ProgettoAPI.DL.Repositories
{
    public class AulaRepository : IAulaRepository
    {
        private readonly ScuolaContext _context;

        public AulaRepository(ScuolaContext context)
        {
            _context = context;
        }

        public async Task<List<Aula>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
        {
            var query = _context.Aula.AsNoTracking();

            if (!includeDeleted)
            {
                query = query.Where(a => !a.IsEliminato);
            }

            return await query
                .OrderBy(a => a.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<Aula?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Aula
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsEliminato, cancellationToken);
        }

        public async Task<List<Aula>> GetByCapienzaAsync(int capienzaMinima, CancellationToken cancellationToken = default)
        {
            return await _context.Aula
                .AsNoTracking()
                .Where(a => !a.IsEliminato && a.Capienza >= capienzaMinima)
                .OrderBy(a => a.Capienza)
                .ToListAsync(cancellationToken);
        }

        public async Task<Aula> CreateAsync(Aula aula, CancellationToken cancellationToken = default)
        {
            _context.Aula.Add(aula);
            await _context.SaveChangesAsync(cancellationToken);
            return aula;
        }

        public async Task<bool> UpdateAsync(Aula aula, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Aula
                .FirstOrDefaultAsync(a => a.Id == aula.Id && !a.IsEliminato, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            existing.NomeAula = aula.NomeAula;
            existing.Capienza = aula.Capienza;
            existing.IsEliminato = aula.IsEliminato;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Aula
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsEliminato, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            existing.IsEliminato = true;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Aula
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            var hasStudents = await _context.Studente
                .AnyAsync(s => s.FkAula == id, cancellationToken);

            if (hasStudents)
            {
                throw new InvalidOperationException(
                    $"Impossibile eliminare definitivamente l'aula {id}: sono presenti studenti associati.");
            }

            _context.Aula.Remove(existing);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
