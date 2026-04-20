using EquinoxBE.Dto;
using EquinoxBES.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System.Text;

namespace EquinoxBES.Controllers
{
    public class SaleController : Controller
    {
        private const string SessionKeyDetails = "SaleDetails";
        private const string SessionKeyCustomerId = "SaleCustomerId";
        private const string SessionKeyUserId = "SaleUserId";
        private readonly string apiUrl = "http://localhost:5025/api/Sale";
        
        private readonly string productApiUrl = "http://localhost:5025/api/Product";
        private readonly string customerApiUrl = "http://localhost:5025/api/Customer";

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}");
            var customer = JsonConvert.DeserializeObject<List<SaleResponse>>(response);
            return View(customer);
        }

        public async Task<IActionResult> ViewProducts()
        {
            var p = await GetProductsAsync();
            return View(p);
        }

        public async Task<IActionResult> ViewCart()
        {
            var details = HttpContext.Session.GetObjectFromJson<List<SaleDetailRequest>>(SessionKeyDetails) ?? new();
            ViewBag.Customers = await GetCustomersAsync();
            return View(details);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await GetCustomersAsync();
            ViewBag.Products = await GetProductsAsync();

            var details = HttpContext.Session.GetObjectFromJson<List<SaleDetailRequest>>(SessionKeyDetails) ?? new();
            var customerId = HttpContext.Session.GetInt32(SessionKeyCustomerId);
            var userId = HttpContext.Session.GetInt32(SessionKeyUserId);

            ViewBag.Details = details;
            ViewBag.SelectedCustomerId = customerId;
            ViewBag.SelectedUserId = userId;

            return View();
        }

        [HttpPost]
        public IActionResult AddDetail(SaleDetailRequest detail)
        {
            var details = HttpContext.Session.GetObjectFromJson<List<SaleDetailRequest>>(SessionKeyDetails) ?? new();

            var existing = details.FirstOrDefault(d => d.ProductId == detail.ProductId);
            if (existing != null)
                existing.Quantity += detail.Quantity;
            else
                details.Add(detail);
            HttpContext.Session.SetObjectAsJson(SessionKeyDetails, details);
            return RedirectToAction(nameof(ViewProducts));
        }

        [HttpPost]
        public IActionResult SaveCustomerAndUser(int customerId, int userId)
        {
            HttpContext.Session.SetInt32(SessionKeyCustomerId, customerId);
            HttpContext.Session.SetInt32(SessionKeyUserId, userId);
            return RedirectToAction(nameof(Create));
        }

        [HttpPost]
        public async Task<IActionResult> CreateSale()
        {
            var details = HttpContext.Session.GetObjectFromJson<List<SaleDetailRequest>>(SessionKeyDetails);
            var customerId = HttpContext.Session.GetInt32(SessionKeyCustomerId);
            var userId = HttpContext.Session.GetInt32(SessionKeyUserId);

            if (details == null || details.Count == 0 || customerId == null || userId == null)
            {
                ModelState.AddModelError("", "Complete los campos y agregue productos.");
                return RedirectToAction(nameof(Create));
            }

            var saleRequest = new SaleRequest
            {
                CustomerId = customerId.Value,
                UserId = userId.Value,
                SaleDetails = details
            };

            using var client = new HttpClient();
            var json = JsonConvert.SerializeObject(saleRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrl, content);

            HttpContext.Session.Remove(SessionKeyDetails);
            HttpContext.Session.Remove(SessionKeyCustomerId);
            HttpContext.Session.Remove(SessionKeyUserId);
            return RedirectToAction(nameof(Index));
        }


        private async Task<List<ProductResponse>> GetProductsAsync()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync(productApiUrl);
            return JsonConvert.DeserializeObject<List<ProductResponse>>(response);
        }

        private async Task<List<CustomerResponse>> GetCustomersAsync()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync(customerApiUrl);
            return JsonConvert.DeserializeObject<List<CustomerResponse>>(response);
        }
    }
}
