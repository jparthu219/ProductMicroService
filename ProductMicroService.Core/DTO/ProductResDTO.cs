using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMicroService.Core.DTO
{
    public class ProductResDTO
    {
        public Guid ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? QuantityInStock { get; set; }
    }
}
