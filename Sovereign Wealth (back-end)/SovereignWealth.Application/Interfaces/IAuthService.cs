using SovereignWealth.Application.DTOs;
using System.Threading.Tasks;

namespace SovereignWealth.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}