using EquinoxBE.Dto;
using EquinoxBE.Entities;
using EquinoxBE.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquinoxBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BrandResponse>>> GetAll()
        {
            var brands = await _brandService.GetAllBrandsAsync();
            return Ok(brands);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BrandResponse>> Get(int id)
        {
            var brand = await _brandService.GetBrandAsync(id);
            if (brand == null) return NotFound();
            return Ok(brand);
        }

        [HttpPost]
        public async Task<ActionResult<BrandResponse>> Create([FromBody] BrandRequest request)
        {
            var created = await _brandService.CreateBrandAsync(request);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BrandResponse>> Put(int id, [FromBody] BrandRequest request)
        {
            var updated = await _brandService.UpdateBrandAsync(id, request);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Brand>> Delete(int id)
        {
            var result = await _brandService.DeleteBrandAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
