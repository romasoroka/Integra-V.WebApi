using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.SubCategories.Commands
{
    public class CreateSubCategoryCommand
    {
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }
}
