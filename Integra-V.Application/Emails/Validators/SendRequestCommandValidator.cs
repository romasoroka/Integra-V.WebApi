using FluentValidation;
using Integra_V.Application.Emails.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Emails.Validators
{
    public class SendRequestCommandValidator : AbstractValidator<SendRequestCommand>
    {
        public SendRequestCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(50).WithMessage("First name must be less than 50 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .MaximumLength(50).WithMessage("Last name must be less than 50 characters");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?[0-9\s\-]{7,20}$").WithMessage("Phone number format is invalid");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email format is invalid");

            RuleFor(x => x.Message)
                .MaximumLength(1000).WithMessage("Message must be less than 1000 characters");
        }
    }
}
