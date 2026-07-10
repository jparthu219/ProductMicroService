using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductMicroService.Core.DTO;
using ProductMicroService.Core.Entities;
using ProductMicroService.Core.IRepo;
using ProductMicroService.Core.IServices;

namespace ProductMicroService.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }
        
        public async Task<ProductResDTO> CreateProductAsync(ProductReqDTO productReqDTO)
        {
            var product = new Product
            {
                ProductID = Guid.NewGuid(),
                ProductName = productReqDTO.ProductName,
                Category = productReqDTO.Category.ToString(),
                UnitPrice = productReqDTO.UnitPrice,
                QuantityInStock = productReqDTO.QuantityInStock
            };
            var createdProduct = await _productRepo.CreateProductAsync(product);
            return new ProductResDTO
            {
                ProductID = createdProduct.ProductID,
                ProductName = createdProduct.ProductName,
                Category = createdProduct.Category,
                UnitPrice = createdProduct.UnitPrice,
                QuantityInStock = createdProduct.QuantityInStock
            };
        }
        public async Task<ProductResDTO> GetProductByIdAsync(Guid productId)
        {
           var product =  await _productRepo.GetProductByIdAsync(productId);
            return new ProductResDTO
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Category = product.Category,
                UnitPrice = product.UnitPrice,
                QuantityInStock = product.QuantityInStock
            };
        }
        public async Task<IEnumerable<ProductResDTO>> GetAllProductsAsync()
        {
            var products = await _productRepo.GetAllProductsAsync();
            return products.Select(product => new ProductResDTO
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Category = product.Category,
                UnitPrice = product.UnitPrice,
                QuantityInStock = product.QuantityInStock
            });
        }
        public async Task<ProductResDTO> UpdateProductAsync(Guid productId, ProductReqDTO productReqDTO)
        {
            var product = await _productRepo.GetProductByIdAsync(productId);
            if (product == null)
            {
                return null;
            }
            product.ProductName = productReqDTO.ProductName;
            product.Category = productReqDTO.Category.ToString();
            product.UnitPrice = productReqDTO.UnitPrice;
            product.QuantityInStock = productReqDTO.QuantityInStock;
            var updatedProduct = await _productRepo.UpdateProductAsync(product);
            return new ProductResDTO
            {
                ProductID = updatedProduct.ProductID,
                ProductName = updatedProduct.ProductName,
                Category = updatedProduct.Category,
                UnitPrice = updatedProduct.UnitPrice,
                QuantityInStock = updatedProduct.QuantityInStock
            };
        }
        public async Task<bool> DeleteProductAsync(Guid productId)
        {
            return await _productRepo.DeleteProductAsync(productId);
        }
        public async Task<IEnumerable<ProductResDTO>> SearchProductsAsync(string searchTerm)
        {
            var products = await _productRepo.GetAllProductsAsync();
            var filteredProducts = products.Where(p => p.ProductName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || p.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            return filteredProducts.Select(product => new ProductResDTO
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Category = product.Category,
                UnitPrice = product.UnitPrice,
                QuantityInStock = product.QuantityInStock
            });
        }
    }
}
