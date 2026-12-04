using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        /// <summary>
        /// Autentica l'utente e restituisce un token JWT Bearer.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public ActionResult<LoginResponseDto> Login([FromBody] CredenzialeDto credenziali)
        {
            var result = _loginService.Login(credenziali);
            if (result is null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Credenziali non valide",
                    Detail = "Username o password errati."
                });
            }

            return Ok(result);
        }
    }
}
