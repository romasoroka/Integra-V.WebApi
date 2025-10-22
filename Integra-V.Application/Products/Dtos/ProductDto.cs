using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Products.Dtos
{

        public class ProductDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public int SubCategoryId { get; set; }
            public string SubCategoryName { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string ShortDescription { get; set; } = string.Empty;
            public List<string> ProductImages { get; set; } = new();
            public List<ProductSpecificationDto> Specifications { get; set; } = new();

    }
}
