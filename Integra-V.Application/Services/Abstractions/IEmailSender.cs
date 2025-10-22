using Integra_V.Application.Emails.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services.Abstractions
{
    public interface IEmailService
    {
        Task SendEmailAsync(SendRequestCommand request);
    }
}
