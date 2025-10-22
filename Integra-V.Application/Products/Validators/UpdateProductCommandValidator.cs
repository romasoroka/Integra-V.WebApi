using FluentValidation;
using Integra_V.Application.Products.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Products.Validators
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("Id продукту має бути більшим за 0.");

            RuleFor(p => p.Name)
               .NotEmpty().WithMessage("Назва продукту є обов’язковою.")
               .MaximumLength(200).WithMessage("Назва не може перевищувати 200 символів.");

            RuleFor(p => p.Price)
              .GreaterThanOrEqualTo(0)
              .WithMessage("Ціна не може бути від’ємною.");


            RuleFor(p => p.CategoryId)
                .GreaterThan(0).WithMessage("Необхідно вказати категорію.");

            RuleFor(p => p.ShortDescription)
                .NotEmpty().WithMessage("Короткий опис є обов’язковим.")
                .MaximumLength(500);

            RuleFor(p => p.Description)
                .NotEmpty().WithMessage("Опис не може бути порожнім.")
                .MaximumLength(2000);

        }
    }
}
