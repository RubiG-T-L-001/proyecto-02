using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Mappers
{
    public static class AuthMapper
    {
        public static AccountUser ToEntity(RegisterRequest request)
        {
            return new AccountUser
            {
                Username = request.Username,
                PasswordHash = request.Password,
                Email = request.Email,
                CreatedAt = DateTime.Now
            };
        }

        public static UserResponse ToResponse(AccountUser user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Rol=user.Rol,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
