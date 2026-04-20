using EquinoxBE.Dto;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;
using EquinoxBES.Dto;

namespace EquinoxBES.Controllers
{
    public class AuthController : Controller
    {
        private readonly string apiUrl = "http://localhost:5025/api/Auth";
        
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(UserRequest user)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");
            // Realiza la solicitud POST
            var response = await client.PostAsync($"{apiUrl}/register", content);
            // Verifica si la respuesta fue exitosa
            if (response.IsSuccessStatusCode)
            {
                // Intenta leer y deserializar el contenido como JSON
                var responseBody = await response.Content.ReadAsStringAsync();

                try
                {
                    var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);

                    // Si es JSON válido, redirige a Index
                    TempData["SuccessMessage"] = "Usuario registrado exitosamente.";
                    return RedirectToAction("Index");
                }
                catch (JsonException)
                {
                    // Si no es JSON válido, muestra mensaje de error
                    TempData["Error"] = "La respuesta del servidor no tiene el formato esperado.";
                    return RedirectToAction("Index");
                }
            }
            else
            {
                // Si el estado de la respuesta no es exitoso
                TempData["Error"] = $"Error en la solicitud: {response.StatusCode}";
                return RedirectToAction("Index");
            }
        }
        public async Task<IActionResult> Index(LoginRequest login)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{apiUrl}/login", content);
            if (response.IsSuccessStatusCode)
            {
                // Leer la respuesta JSON
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var userResponse = JsonConvert.DeserializeObject<UserResponse>(jsonResponse);
                if (userResponse != null)
                {
                    // Guardar la información del usuario en claims
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userResponse.Username),
                new Claim(ClaimTypes.Role, userResponse.Rol!),
                // Puedes agregar más claims si es necesario
            };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        // Configurar la expiración de la cookie si es necesario
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60),
                        IsPersistent = true
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    // Verificar el rol del usuario
                    if (userResponse.Rol == "ADMIN")
                    {
                        return RedirectToAction("Index", "Sale");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Sale"); // Todos van a la misma página pero verán diferentes opciones
                    }
                }
            }
            // Si el login no es exitoso, redirigir nuevamente al login o mostrar un mensaje de error
            TempData["ErrorMessage"] = "Usuario o contraseña incorrectos.";
            return View(); // Redirigir a la vista de login
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Sale");
        }
    }
}
