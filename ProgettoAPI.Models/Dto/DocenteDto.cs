using System.ComponentModel.DataAnnotations;

namespace ProgettoAPI.Models.Dto
{
    public class DocenteDto : PersonaDto
    {
        [Range(0, 60)]
        public int AnzianitaServizio { get; set; }

        [Range(0, 1000000)]
        public decimal Stipendio { get; set; }
    }
}
