using ProgettoAPI.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace ProgettoAPI.Models.Dto
{
    public class PersonaDto
    {
        public int? Id { get; set; }

        [Required]
        [StringLength(16, MinimumLength = 16)]
        public string CodiceFiscale { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Cognome { get; set; } = string.Empty;

        [EnumDataType(typeof(SessoEnum))]
        public SessoEnum Sesso { get; set; }

        public DateOnly DataNascita { get; set; }
    }
}
