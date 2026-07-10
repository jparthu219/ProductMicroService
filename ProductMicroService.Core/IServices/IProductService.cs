using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductMicroService.Core.DTO;
using ProductMicroService.Core.Entities;

namespace ProductMicroService.Core.IServices
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResDTO>> GetAllProductsAsync();
        Task<ProductResDTO> GetProductByIdAsync(Guid productId);
        Task<ProductResDTO> CreateProductAsync(ProductReqDTO productReqDTO);
        Task<ProductResDTO> UpdateProductAsync(Guid productId, ProductReqDTO productReqDTO);
        Task<bool> DeleteProductAsync(Guid productId);
        Task<IEnumerable<ProductResDTO>> SearchProductsAsync(string searchTerm);
    }
}
