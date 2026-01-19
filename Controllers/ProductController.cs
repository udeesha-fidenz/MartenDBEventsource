using MartenDB.Aggregates;
using MartenDB.Services;
using Microsoft.AspNetCore.Mvc;

namespace MartenDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductCreated created)
        {
            var id = await _service.CreateProductAsync(created);
            return Ok(new { StreamId = id });
        }

        [HttpPost("{id}/add")]
        public async Task<IActionResult> Add(Guid id, [FromBody] ProductAdded added)
        {
            await _service.AddProductAsync(id, added);
            return Ok();
        }

        [HttpPost("{id}/delete")]
        public async Task<IActionResult> Delete(Guid id, [FromBody] ProductDeleted deleted)
        {
            await _service.DeleteProductAsync(id, deleted);
            return Ok();
        }

        [HttpPost("{id}/discount")]
        public async Task<IActionResult> Discount(Guid id, [FromBody] ProductDiscounted discounted)
        {
            await _service.DiscountProductAsync(id, discounted);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var product = await _service.GetProductAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }
    }
}
