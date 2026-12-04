using ProgettoAPI.DL.Models;
using ProgettoAPI.Models.Dto;
using ProgettoAPI.Models.Enum;

namespace ProgettoAPI.BL.Mappers
{
    public static class MappingExtensions
    {
        public static AulaDto ToDto(this Aula entity)
        {
            return new AulaDto
            {
                Id = entity.Id,
                NomeAula = entity.NomeAula,
                Capienza = entity.Capienza,
                IsEliminato = entity.IsEliminato
            };
        }

        public static Aula ToEntity(this AulaDto dto)
        {
            return new Aula
            {
                Id = dto.Id ?? 0,
                NomeAula = dto.NomeAula.Trim(),
                Capienza = dto.Capienza,
                IsEliminato = dto.IsEliminato
            };
        }

        public static DocenteDto ToDto(this Docente entity)
        {
            return new DocenteDto
            {
                Id = entity.Id,
                CodiceFiscale = entity.CodiceFiscale,
                Nome = entity.Nome,
                Cognome = entity.Cognome,
                Sesso = (SessoEnum)entity.Sesso,
                DataNascita = entity.DataNascita,
                AnzianitaServizio = entity.AnzianitaServizio,
                Stipendio = entity.Stipendio
            };
        }

        public static Docente ToEntity(this DocenteDto dto)
        {
            return new Docente
            {
                Id = dto.Id ?? 0,
                CodiceFiscale = dto.CodiceFiscale.Trim().ToUpperInvariant(),
                Nome = dto.Nome.Trim(),
                Cognome = dto.Cognome.Trim(),
                Sesso = (int)dto.Sesso,
                DataNascita = dto.DataNascita,
                AnzianitaServizio = dto.AnzianitaServizio,
                Stipendio = dto.Stipendio
            };
        }

        public static StudenteDto ToDto(this Studente entity)
        {
            return new StudenteDto
            {
                Id = entity.Id,
                CodiceFiscale = entity.CodiceFiscale,
                Nome = entity.Nome,
                Cognome = entity.Cognome,
                Sesso = (SessoEnum)entity.Sesso,
                DataNascita = entity.DataNascita,
                AnnoClasse = entity.AnnoClasse,
                FkAula = entity.FkAula,
                Aula = entity.FkAulaNavigation is not null && !entity.FkAulaNavigation.IsEliminato
                    ? entity.FkAulaNavigation.ToDto()
                    : null
            };
        }

        public static Studente ToEntity(this StudenteDto dto)
        {
            return new Studente
            {
                Id = dto.Id ?? 0,
                CodiceFiscale = dto.CodiceFiscale.Trim().ToUpperInvariant(),
                Nome = dto.Nome.Trim(),
                Cognome = dto.Cognome.Trim(),
                Sesso = (int)dto.Sesso,
                DataNascita = dto.DataNascita,
                AnnoClasse = dto.AnnoClasse,
                FkAula = dto.FkAula
            };
        }
    }
}
