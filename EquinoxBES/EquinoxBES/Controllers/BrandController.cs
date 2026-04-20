
using EquinoxBE.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace EquinoxBES.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class BrandController : Controller
    {
        private readonly string apiUrl = "http://localhost:5025/api/Brand";

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}");
            var brands = JsonConvert.DeserializeObject<List<BrandResponse>>(response);
            return View(brands);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(BrandRequest brand)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(brand), Encoding.UTF8, "application/json");
            await client.PostAsync($"{apiUrl}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
           using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}/{id}");
            var brand = JsonConvert.DeserializeObject<BrandResponse>(response);
            return View(brand);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BrandResponse brand)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(brand), Encoding.UTF8, "application/json");
            await client.PutAsync($"{apiUrl}/{brand.Id}", content);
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
