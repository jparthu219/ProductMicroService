using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMicroService.Core.DTO
{
    public class ProductReqDTO
    {
        [Required]
        public string ProductName { get; set; }
        [Required]
        public CategoryOptions Category { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? QuantityInStock { get; set; }
    }
}
