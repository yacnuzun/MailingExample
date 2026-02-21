using Business.Abstract;
using Core.Utilities.Chaching.Redis.Abstract;
using Core.Utilities.Result;
using DataAccess.Abstarct;
using Entities.Concrete;
using Entities.Dto_s;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        
        [HttpGet("getproducts")]
        public IActionResult GetProducts(string? category)
        {
            var result=_productService.GetProducts(category);
            if (result.ErrorCode == (int)StatusCodes.Status200OK)
                return Ok(result);
            else
                return BadRequest();
        }

        [HttpPost("addproduct")]
        public async Task<IActionResult> AddProduct(ProductDto product)
        {
            var productEntity = new Product
            {
                Id = product.Id,
                Category = product.Category,
                CreateDate = DateTime.UtcNow,
                Description = product.Description,
                Status = 1,
                Unit = product.Unit,
                UnitPrice = product.UnitPrice,
            };
            var result = await _productService.Add(productEntity);
            if (result.Status == Statuses.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}