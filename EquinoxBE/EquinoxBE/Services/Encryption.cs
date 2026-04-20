using BCrypt.Net;
namespace EquinoxBE.Services
{
    public class Encryption
    {
        // Generar hash de contraseña
        public static string EncriptarClave(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Verificar la contraseña en el login
        public static bool VerificarClave(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
