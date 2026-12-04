using System.ComponentModel.DataAnnotations;

namespace ProgettoAPI.Models.Dto
{
    public class AulaDto
    {
        public int? Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string NomeAula { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int Capienza { get; set; }

        public bool IsEliminato { get; set; } = false;
    }
}
