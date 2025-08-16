using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Product.Application.DTOs;
using Product.Infrastructure.Services;


namespace Product.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }
        [HttpPost("create")]
        public IActionResult CreateProduct(ProductDTO product)
        {
            _service.Create(product);
            return Ok();
        }
        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll(int page = 1)
        {
            var allProduct = await _service.GetAll(page);
            return Ok(allProduct);
        }
        [HttpGet("/getByProduct")]
        public  async Task<IActionResult> GetByProduct(int productId)
        {
            var product = await _service.GetById(productId);
            return Ok(product);
        }
        [HttpGet("/getUrl")]
        public async Task<IActionResult> GetProductUrl(int productId)
        {
            var productUrl = await _service.GetProductUrl(productId);
            return Ok(productUrl);
        }
        [HttpPut("update")]
        public async Task<IActionResult> Update(ProductDTO product)
        {
            await _service.Update(product);
            return Ok();
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(int productId)
        {
            await _service.Delete(productId);
            return Ok();
        }
    }
}
