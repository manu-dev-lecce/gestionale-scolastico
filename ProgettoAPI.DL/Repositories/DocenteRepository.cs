using Microsoft.EntityFrameworkCore;
using ProgettoAPI.DL.Data;
using ProgettoAPI.DL.Models;
using ProgettoAPI.DL.Repositories.IRepositories;

namespace ProgettoAPI.DL.Repositories
{
    public class DocenteRepository : IDocenteRepository
    {
        private readonly ScuolaContext _context;

        public DocenteRepository(ScuolaContext context)
        {
            _context = context;
        }

        public async Task<List<Docente>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Docente
                .AsNoTracking()
                .OrderBy(d => d.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<Docente?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Docente
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        public async Task<List<Docente>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var term = name.Trim().ToLower();

            return await _context.Docente
                .AsNoTracking()
                .Where(d => d.Nome.ToLower().Contains(term) || d.Cognome.ToLower().Contains(term))
                .OrderBy(d => d.Cognome)
                .ThenBy(d => d.Nome)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Docente>> GetByAnzianitaAsync(int anzianitaMinima, CancellationToken cancellationToken = default)
        {
            return await _context.Docente
                .AsNoTracking()
                .Where(d => d.AnzianitaServizio >= anzianitaMinima)
                .OrderByDescending(d => d.AnzianitaServizio)
                .ToListAsync(cancellationToken);
        }

        public async Task<Docente> CreateAsync(Docente docente, CancellationToken cancellationToken = default)
        {
            _context.Docente.Add(docente);
            await _context.SaveChangesAsync(cancellationToken);
            return docente;
        }

        public async Task<bool> UpdateAsync(Docente docente, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Docente
                .FirstOrDefaultAsync(d => d.Id == docente.Id, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            existing.CodiceFiscale = docente.CodiceFiscale;
            existing.Nome = docente.Nome;
            existing.Cognome = docente.Cognome;
            existing.Sesso = docente.Sesso;
            existing.DataNascita = docente.DataNascita;
            existing.AnzianitaServizio = docente.AnzianitaServizio;
            existing.Stipendio = docente.Stipendio;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Docente
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            _context.Docente.Remove(existing);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
