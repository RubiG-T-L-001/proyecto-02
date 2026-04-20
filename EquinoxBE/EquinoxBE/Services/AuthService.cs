using EquinoxBE.Context;
using EquinoxBE.Dto;
using EquinoxBE.Entities;
using EquinoxBE.Interfaces;
using EquinoxBE.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EquinoxBE.Services
{
    public class AuthService : IAuthService
    {
        private readonly EquinoxDbContext _context;

        public AuthService(EquinoxDbContext context)
        {
            _context = context;
        }

        public async Task<UserResponse?> RegisterAsync(RegisterRequest request)
        {
            // Validar datos de entrada
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                throw new ArgumentException("Todos los campos son obligatorios.");
            }
            // Verificar si el usuario ya existe
            if (await _context.AccountUsers.AnyAsync(u => u.Email!.ToLower() == request.Email.ToLower()))
                                                        
            {
                throw new InvalidOperationException("El nombre de usuario ya está en uso.");
            }
            if (await _context.AccountUsers.AnyAsync(u => u.Username == request.Username))
                return null;
            // Determinar el rol del usuario
            string role = await _context.AccountUsers.AnyAsync(u => u.Rol == "ADMIN") ? "USER" : "ADMIN";
            // Crear y registrar el usuario
            var user = new AccountUser
            {
                Username = request.Username,
                PasswordHash = Encryption.EncriptarClave(request.Password), // Hash directamente
                Email = request.Email,
                CreatedAt = DateTime.Now
            };
            _context.AccountUsers.Add(user);
            await _context.SaveChangesAsync();

            return AuthMapper.ToResponse(user);
        }

        public async Task<UserResponse?> LoginAsync(LoginRequest request)
        {
            // Validar datos de entrada
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("El nombre de usuario y la contraseña son obligatorios.");
            }
            var user = await _context.AccountUsers
                            .FirstOrDefaultAsync(u => u.Username == request.Username);

            // Verificar usuario y contraseña
            if (user == null || !Encryption.VerificarClave(request.Password, user.PasswordHash))
            {
                return null;
            }

            return AuthMapper.ToResponse(user);
        }
    }
}
