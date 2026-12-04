using Microsoft.EntityFrameworkCore;
using ProgettoAPI.DL.Data;
using ProgettoAPI.DL.Models;
using ProgettoAPI.DL.Repositories.IRepositories;

namespace ProgettoAPI.DL.Repositories
{
    public class StudenteRepository : IStudenteRepository
    {
        private readonly ScuolaContext _context;

        public StudenteRepository(ScuolaContext context)
        {
            _context = context;
        }

        public async Task<List<Studente>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Studente
                .AsNoTracking()
                .Include(s => s.FkAulaNavigation)
                .OrderBy(s => s.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<Studente?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Studente
                .AsNoTracking()
                .Include(s => s.FkAulaNavigation)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<List<Studente>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var term = name.Trim().ToLower();

            return await _context.Studente
                .AsNoTracking()
                .Include(s => s.FkAulaNavigation)
                .Where(s => s.Nome.ToLower().Contains(term) || s.Cognome.ToLower().Contains(term))
                .OrderBy(s => s.Cognome)
                .ThenBy(s => s.Nome)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Studente>> GetByAulaAsync(int idAula, CancellationToken cancellationToken = default)
        {
            return await _context.Studente
                .AsNoTracking()
                .Include(s => s.FkAulaNavigation)
                .Where(s => s.FkAula == idAula)
                .OrderBy(s => s.Cognome)
                .ThenBy(s => s.Nome)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Studente>> GetByAnnoAsync(int anno, CancellationToken cancellationToken = default)
        {
            return await _context.Studente
                .AsNoTracking()
                .Include(s => s.FkAulaNavigation)
                .Where(s => s.AnnoClasse == anno)
                .OrderBy(s => s.Cognome)
                .ThenBy(s => s.Nome)
                .ToListAsync(cancellationToken);
        }

        public async Task<Studente> CreateAsync(Studente studente, CancellationToken cancellationToken = default)
        {
            _context.Studente.Add(studente);
            await _context.SaveChangesAsync(cancellationToken);

            if (studente.FkAula.HasValue)
            {
                await _context.Entry(studente)
                    .Reference(s => s.FkAulaNavigation)
                    .LoadAsync(cancellationToken);
            }

            return studente;
        }

        public async Task<bool> UpdateAsync(Studente studente, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Studente
                .FirstOrDefaultAsync(s => s.Id == studente.Id, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            existing.CodiceFiscale = studente.CodiceFiscale;
            existing.Nome = studente.Nome;
            existing.Cognome = studente.Cognome;
            existing.Sesso = studente.Sesso;
            existing.DataNascita = studente.DataNascita;
            existing.AnnoClasse = studente.AnnoClasse;
            existing.FkAula = studente.FkAula;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Studente
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (existing is null)
            {
                return false;
            }

            _context.Studente.Remove(existing);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
