using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponse?> RegisterAsync(RegisterRequest request);
        Task<UserResponse?> LoginAsync(LoginRequest request);
    }
}
