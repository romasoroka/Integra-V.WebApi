using Integra_V.Application.Login.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services.Abstractions
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginCommand command);
    }
}
