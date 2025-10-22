using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Integra_V.Domain.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int? CategoryId { get; set; }

        public Category? Category { get; set; }
        public int? SubCategoryId { get; set; }     
        public SubCategory? SubCategory { get; set; }

        public string Description { get; set; } = string.Empty;

        public string ShortDescription { get; set; } = string.Empty;
        public string ProductImagesJson { get; set; } = string.Empty;

        public string SpecificationsJson { get; set; } = string.Empty;

        [NotMapped]
        public List<string> ProductImages
        {
            get => string.IsNullOrEmpty(ProductImagesJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(ProductImagesJson)!;

            set => ProductImagesJson = JsonSerializer.Serialize(value ?? new List<string>());
        }
        [NotMapped]
        public List<ProductSpecification> Specifications
        {
            get => string.IsNullOrEmpty(SpecificationsJson)
                ? new List<ProductSpecification>()
                : JsonSerializer.Deserialize<List<ProductSpecification>>(SpecificationsJson)!;
            set => SpecificationsJson = JsonSerializer.Serialize(value ?? new List<ProductSpecification>());
        }

    }
}
