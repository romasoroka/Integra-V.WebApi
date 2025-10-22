using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Reviews.Dtos
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty; 
    }
}
