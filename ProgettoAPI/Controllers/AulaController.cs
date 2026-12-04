using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AulaController : ControllerBase
    {
        private readonly IAulaService _aulaService;

        public AulaController(IAulaService aulaService)
        {
            _aulaService = aulaService;
        }

        /// <summary>
        /// Restituisce l'elenco delle aule (escludendo di default quelle eliminate logicamente).
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<AulaDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AulaDto>>> GetAll(
            [FromQuery] bool includeDeleted = false,
            CancellationToken cancellationToken = default)
        {
            var aule = await _aulaService.GetAllAsync(includeDeleted, cancellationToken);
            return Ok(aule);
        }

        /// <summary>
        /// Restituisce il dettaglio di un'aula per ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AulaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AulaDto>> GetById(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var aula = await _aulaService.GetByIdAsync(id, cancellationToken);
            return aula is null ? NotFound() : Ok(aula);
        }

        /// <summary>
        /// Restituisce le aule con capienza almeno pari a quella indicata.
        /// </summary>
        [HttpGet("capienza/{minima:int}")]
        [ProducesResponseType(typeof(List<AulaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<AulaDto>>> GetByCapienza(
            [FromRoute] int minima,
            CancellationToken cancellationToken = default)
        {
            var aule = await _aulaService.GetByCapienzaAsync(minima, cancellationToken);
            return Ok(aule);
        }

        /// <summary>
        /// Crea una nuova aula (solo ruolo Admin).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(AulaDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AulaDto>> Create(
            [FromBody] AulaDto aula,
            CancellationToken cancellationToken = default)
        {
            var created = await _aulaService.CreateAsync(aula, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Aggiorna un'aula esistente (solo ruolo Admin).
        /// </summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] AulaDto aula,
            CancellationToken cancellationToken = default)
        {
            var updated = await _aulaService.UpdateAsync(id, aula, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>
        /// Effettua l'eliminazione logica di un'aula (solo ruolo Admin).
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SoftDelete(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var deleted = await _aulaService.SoftDeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }

        /// <summary>
        /// Effettua l'eliminazione fisica di un'aula se non ha studenti associati (solo ruolo Admin).
        /// </summary>
        [HttpDelete("{id:int}/permanent")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeletePermanent(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var deleted = await _aulaService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
