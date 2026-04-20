using EquinoxBE.Dto;
using EquinoxBE.Entities;
using EquinoxBE.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquinoxBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleResponse>>> GetAll()
        {
            var sales = await _saleService.GetAllAsync();
            return Ok(sales);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SaleResponse>> GetById(int id)
        {
            var sale = await _saleService.GetByIdAsync(id);
            if (sale == null) return NotFound();
            return Ok(sale);
        }

        [HttpPost]
        public async Task<ActionResult<SaleResponse>> Create([FromBody] SaleRequest request)
        {
            await _saleService.CreateAsync(request);
            return Ok("se creo tu venta");
        }
    }
}
