using EquinoxBE.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace EquinoxBES.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class ProductController : Controller
    {
        private readonly string apiUrlProduct = "http://localhost:5025/api/Product";
        private readonly string apiUrlCategory = "http://localhost:5025/api/Category";
        private readonly string apiUrlBrand = "http://localhost:5025/api/Brand";

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync(apiUrlProduct);
            var products = JsonConvert.DeserializeObject<List<ProductResponse>>(response);
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await GetCategoriesAsync();
            ViewBag.Brands = await GetBrandsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductRequest product)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(product), Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrlProduct, content);

            if (response.IsSuccessStatusCode)
            {
                // Supongamos que el API devuelve el producto creado con su código (por ejemplo, P001)
                var responseContent = await response.Content.ReadAsStringAsync();
                var createdProduct = JsonConvert.DeserializeObject<ProductResponse>(responseContent);

                if (product.ProductImage != null && product.ProductImage.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imageProduct");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = $"{createdProduct!.Id}.png";
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ProductImage.CopyToAsync(stream);
                    }
                }

                return RedirectToAction("Index");
            }

            return View(product);
        }


        public async Task<IActionResult> Edit(int id)
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync($"{apiUrlProduct}/{id}");
            var product = JsonConvert.DeserializeObject<ProductResponse>(response);

            ViewBag.Categories = await GetCategoriesAsync();
            ViewBag.Brands = await GetBrandsAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductRequest product, int id)
        {
            using var client = new HttpClient();
            var content = new StringContent(JsonConvert.SerializeObject(product), Encoding.UTF8, "application/json");
            await client.PutAsync($"{apiUrlProduct}/{id}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            using var client = new HttpClient();
            await client.DeleteAsync($"{apiUrlProduct}/{id}");
            return RedirectToAction("Index");
        }

        private async Task<List<CategoryResponse>> GetCategoriesAsync()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync(apiUrlCategory);
            return JsonConvert.DeserializeObject<List<CategoryResponse>>(response) ?? new List<CategoryResponse>();
        }

        private async Task<List<BrandResponse>> GetBrandsAsync()
        {
            using var client = new HttpClient();
            var response = await client.GetStringAsync(apiUrlBrand);
            return JsonConvert.DeserializeObject<List<BrandResponse>>(response) ?? new List<BrandResponse>();
        }
    }
}
