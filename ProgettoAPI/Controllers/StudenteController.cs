using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudenteController : ControllerBase
    {
        private readonly IStudenteService _studenteService;

        public StudenteController(IStudenteService studenteService)
        {
            _studenteService = studenteService;
        }

        /// <summary>
        /// Restituisce l'elenco di tutti gli studenti con la rispettiva aula associata.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<StudenteDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<StudenteDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var studenti = await _studenteService.GetAllAsync(cancellationToken);
            return Ok(studenti);
        }

        /// <summary>
        /// Restituisce il dettaglio di uno studente per ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(StudenteDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudenteDto>> GetById(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var studente = await _studenteService.GetByIdAsync(id, cancellationToken);
            return studente is null ? NotFound() : Ok(studente);
        }

        /// <summary>
        /// Cerca studenti per nome o cognome.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<StudenteDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<StudenteDto>>> SearchByName(
            [FromQuery] string name,
            CancellationToken cancellationToken = default)
        {
            var studenti = await _studenteService.GetByNameAsync(name, cancellationToken);
            return Ok(studenti);
        }

        /// <summary>
        /// Restituisce gli studenti assegnati a una specifica aula.
        /// </summary>
        [HttpGet("aula/{idAula:int}")]
        [ProducesResponseType(typeof(List<StudenteDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<StudenteDto>>> GetByAula(
            [FromRoute] int idAula,
            CancellationToken cancellationToken = default)
        {
            var studenti = await _studenteService.GetByAulaAsync(idAula, cancellationToken);
            return Ok(studenti);
        }

        /// <summary>
        /// Restituisce gli studenti iscritti all'anno scolastico specificato (1-5).
        /// </summary>
        [HttpGet("anno/{anno:int}")]
        [ProducesResponseType(typeof(List<StudenteDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<StudenteDto>>> GetByAnno(
            [FromRoute] int anno,
            CancellationToken cancellationToken = default)
        {
            var studenti = await _studenteService.GetByAnnoAsync(anno, cancellationToken);
            return Ok(studenti);
        }

        /// <summary>
        /// Inserisce un nuovo studente (solo ruolo Admin).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(StudenteDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudenteDto>> Create(
            [FromBody] StudenteDto studente,
            CancellationToken cancellationToken = default)
        {
            var created = await _studenteService.CreateAsync(studente, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Aggiorna uno studente esistente (solo ruolo Admin).
        /// </summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] StudenteDto studente,
            CancellationToken cancellationToken = default)
        {
            var updated = await _studenteService.UpdateAsync(id, studente, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>
        /// Elimina uno studente per ID (solo ruolo Admin).
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken cancellationToken = default)
        {
            var deleted = await _studenteService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
