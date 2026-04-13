using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.Application.DTOs;
using ProductInventory.Application.Interfaces;

namespace ProductInventory.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound("Không tìm thấy sản phẩm.");
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromQuery] ProductCreateDto request)
        {
            try
            {
                var newProduct = await _productService.CreateProductAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
            }
            catch (ArgumentException ex)
            {
                // Hứng lỗi Validation từ Domain và trả về HTTP 400
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromQuery] ProductUpdateDto request)
        {
            try
            {
                var success = await _productService.UpdateProductAsync(id, request);
                if (!success) return NotFound("Không tìm thấy sản phẩm để cập nhật.");

                return Ok(success);
            }
            catch (ArgumentException ex)
            {
                // Hứng lỗi Validation từ Domain và trả về HTTP 400
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var success = await _productService.DeleteProductAsync(id);
            if (!success) return NotFound("Không tìm thấy sản phẩm để xóa.");

            return Content("");
        }
    }
}