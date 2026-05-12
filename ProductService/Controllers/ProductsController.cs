using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Dtos.Product;
using ProductService.Models;
using ProductService.Services.Abstraction;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductServices _productServices;

        public ProductsController(IProductServices productServices)
        {
            _productServices = productServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productServices.GetAll();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productServices.GetById(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
         [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] UpSertProductDto product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdProduct = await _productServices.Create(product);
            if (createdProduct == null)
                return BadRequest(ModelState);

            return Ok(createdProduct);
        }

        [HttpPut("{id}")]
         [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpSertProductDto product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _productServices.Update(id, product);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
         [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productServices.Delete(id);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("{id}/quantity")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> ReduceQuantity(int id, [FromQuery] int quantity)
        {
            var result = await _productServices.ReduceQuantity(id, quantity);

            if (!result)
                return BadRequest();

            return Ok();
        }
    }
}