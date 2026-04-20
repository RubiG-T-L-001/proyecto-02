using EquinoxBE.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace EquinoxBES.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class CategoryController : Controller
    {
        private readonly string apiUrl = "http://localhost:5025/api/Category";

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}");
            var category = JsonConvert.DeserializeObject<List<CategoryResponse>>(response);
            return View(category);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CategoryRequest category)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(category), Encoding.UTF8, "application/json");
            await client.PostAsync($"{apiUrl}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrl}/{id}");
            var category = JsonConvert.DeserializeObject<CategoryResponse>(response);
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoryResponse category)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(category), Encoding.UTF8, "application/json");
            await client.PutAsync($"{apiUrl}/{category.Id}", content);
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
