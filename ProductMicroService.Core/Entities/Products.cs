using System.ComponentModel.DataAnnotations;

namespace ProductMicroService.Core.Entities
{
    
    public class Product
    {
        [Key]
        public Guid ProductID { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string? Category { get; set; }

        public decimal? UnitPrice { get; set; }

        public int? QuantityInStock { get; set; }
    }
}
