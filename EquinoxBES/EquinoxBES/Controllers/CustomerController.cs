using EquinoxBE.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace EquinoxBES.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class CustomerController : Controller
    {
        private readonly string apiUrl = "http://localhost:5025/api/Customer";

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}");
            var customer= JsonConvert.DeserializeObject<List<CustomerResponse>>(response);
            return View(customer);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CustomerRequest customer)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(customer), Encoding.UTF8, "application/json");
            await client.PostAsync($"{apiUrl}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}/{id}");
            var customer = JsonConvert.DeserializeObject<CustomerResponse>(response);
            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CustomerResponse customer)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(customer), Encoding.UTF8, "application/json");
            await client.PutAsync($"{apiUrl}/{customer.Id}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            using var client = new HttpClient();
            await client.DeleteAsync($"{apiUrl}/{id}");
            return RedirectToAction("Index");
        }
    }
}
