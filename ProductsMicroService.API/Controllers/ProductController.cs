using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductMicroService.Core.DTO;
using ProductMicroService.Core.IServices;

namespace ProductsMicroService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductReqDTO productReqDTO)
        {
            try
            {
                // Validate the input
                if (productReqDTO == null || string.IsNullOrEmpty(productReqDTO.ProductName))
                {
                    return BadRequest("Invalid product data.");
                }
                // Call the service to create the product
                var createdProduct = await _productService.CreateProductAsync(productReqDTO);
                // Return the created product with a 201 Created status

                if (createdProduct == null)
                {
                    return BadRequest("Error creating product.");
                }
                return Ok(createdProduct);
            }
            catch (Exception)
            {
                return BadRequest("An error occurred while creating the product.");
                throw;
            }

        }
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                if (products == null)
                {
                    return NotFound("No products found.");
                }
                return Ok(products);
            }
            catch (Exception)
            {
                return BadRequest("An error occurred while retrieving products.");
                throw;
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found.");
                }
                return Ok(product);
            }
            catch (Exception)
            {
                return BadRequest("An error occurred while retrieving the product.");
                throw;
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductReqDTO productReqDTO)
        {
            try
            {
                if (productReqDTO == null || string.IsNullOrEmpty(productReqDTO.ProductName))
                {
                    return BadRequest("Invalid product data.");
                }
                var updatedProduct = await _productService.UpdateProductAsync(id, productReqDTO);
                if (updatedProduct == null)
                {
                    return NotFound($"Product with ID {id} not found.");
                }
                return Ok(updatedProduct);
            }
            catch (Exception)
            {
                return BadRequest("An error occurred while updating the product.");
                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            try
            {
                var isDeleted = await _productService.DeleteProductAsync(id);
                if (!isDeleted)
                {
                    return NotFound($"Product with ID {id} not found.");
                }
                return Ok($"Product with ID {id} deleted successfully.");
            }
            catch (Exception)
            {
                return BadRequest("An error occurred while deleting the product.");
                throw;
            }
        }
        [HttpGet("{searchTerm}")]
        public async Task<IActionResult> SearchProducts(string searchTerm)
        {
            try
            {
                var products = await _productService.SearchProductsAsync(searchTerm);
                if (products == null || !products.Any())
                {
                    return NotFound($"No products found for search term: {searchTerm}");
                }
                return Ok(products);
            }
            catch (Exception)
            {
                return BadRequest("An error occurred while searching for products.");
                throw;
            }
        }
    }
}
