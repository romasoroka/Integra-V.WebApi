using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Users.Commands
{
    public class CreateUserCommand
    {
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
