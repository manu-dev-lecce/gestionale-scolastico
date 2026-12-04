using ProgettoAPI.Models.Dto;

namespace ProgettoAPI.BL.Services.IServices
{
    public interface ILoginService
    {
        LoginResponseDto? Login(CredenzialeDto credenziali);
    }
}
