using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Reviews.Commands
{
    public class UpdateReviewCommand
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public IFormFile? ReviewImage { get; set; } 
    }
}
