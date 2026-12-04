using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocenteController : ControllerBase
    {
        private readonly IDocenteService _docenteService;

        public DocenteController(IDocenteService docenteService)
        {
            _docenteService = docenteService;
        }

        /// <summary>
        /// Restituisce l'elenco di tutti i docenti.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<DocenteDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DocenteDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var docenti = await _docenteService.GetAllAsync(cancellationToken);
            return Ok(docenti);
        }

        /// <summary>
        /// Restituisce il dettaglio di un docente per ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DocenteDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DocenteDto>> GetById(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var docente = await _docenteService.GetByIdAsync(id, cancellationToken);
            return docente is null ? NotFound() : Ok(docente);
        }

        /// <summary>
        /// Cerca docenti per nome o cognome.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<DocenteDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DocenteDto>>> SearchByName(
            [FromQuery] string name,
            CancellationToken cancellationToken = default)
        {
            var docenti = await _docenteService.GetByNameAsync(name, cancellationToken);
            return Ok(docenti);
        }

        /// <summary>
        /// Restituisce i docenti con anzianità di servizio almeno pari al valore indicato.
        /// </summary>
        [HttpGet("anzianita/{minima:int}")]
        [ProducesResponseType(typeof(List<DocenteDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<DocenteDto>>> GetByAnzianita(
            [FromRoute] int minima,
            CancellationToken cancellationToken = default)
        {
            var docenti = await _docenteService.GetByAnzianitaAsync(minima, cancellationToken);
            return Ok(docenti);
        }

        /// <summary>
        /// Inserisce un nuovo docente (solo ruolo Admin).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(DocenteDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DocenteDto>> Create(
            [FromBody] DocenteDto docente,
            CancellationToken cancellationToken = default)
        {
            var created = await _docenteService.CreateAsync(docente, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Aggiorna un docente esistente (solo ruolo Admin).
        /// </summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] DocenteDto docente,
            CancellationToken cancellationToken = default)
        {
            var updated = await _docenteService.UpdateAsync(id, docente, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>
        /// Elimina un docente per ID (solo ruolo Admin).
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var deleted = await _docenteService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
