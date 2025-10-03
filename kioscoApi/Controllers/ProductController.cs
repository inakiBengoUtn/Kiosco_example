using kioscoApi.DTO;
using kioscoApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace kioscoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var result = await _service.GetAllProducts();
                if (!result.IsSuccess)
                {
                    return StatusCode(result.StatusCode ?? 400, result.UserMessage);
                }
                return Ok(result.Data);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("filter")]
        public IActionResult GetProductByFilter(string? name, string? brand, string? category) 
        { 
            try
            {
                var result = _service.GetProductosByFilter(name, brand, category);
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductDTO p)
        {
            try
            {
                var result = _service.CreateProduct(p);
                if (!result.Result.IsSuccess)
                {
                    return StatusCode(result.Result.StatusCode ?? 400, result.Result.UserMessage);
                }
                return CreatedAtAction(nameof(GetAllProducts), new { id = result.Result.Data });

            } catch (Exception ex)
            {
                return StatusCode(501, ex.Message);
            }
        }

        [HttpPatch("update-price")]
        public IActionResult UpdateProductPrice(int id, decimal? price_cost, decimal? price_sale)
        {
            try
            {
                var result = _service.UpdateProductPrice(id, price_cost, price_sale);
                if (!result.IsSuccess)
                {
                    return StatusCode(result.StatusCode ?? 400, result.UserMessage);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id) 
        { 
            try
            {
                var result = _service.DeleteProduct(id);
                if (!result.IsSuccess)
                    return StatusCode(result.StatusCode ?? 400, result.UserMessage);

                return NoContent();

            } catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
