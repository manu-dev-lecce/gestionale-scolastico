using System.ComponentModel.DataAnnotations;

namespace ProgettoAPI.Models.Dto
{
    public class StudenteDto : PersonaDto
    {
        [Range(1, 5)]
        public int AnnoClasse { get; set; }

        public int? FkAula { get; set; }

        public AulaDto? Aula { get; set; }
    }
}
