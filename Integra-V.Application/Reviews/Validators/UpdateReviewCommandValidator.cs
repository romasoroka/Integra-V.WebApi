using FluentValidation;
using Integra_V.Application.Reviews.Commands;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Reviews.Validators
{
    public class UpdateReviewCommandValidator : AbstractValidator<UpdateReviewCommand>
    {
        public UpdateReviewCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id має бути більшим за 0.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Опис обов’язковий.")
                .MaximumLength(500).WithMessage("Опис не може перевищувати 500 символів.");

            When(x => x.ReviewImage != null, () =>
            {
                RuleFor(x => x.ReviewImage)
                    .Must(BeAValidImage).WithMessage("Файл повинен бути зображенням (jpeg, png, jpg).")
                    .Must(f => f!.Length <= 5 * 1024 * 1024).WithMessage("Розмір файлу не може перевищувати 5 МБ.");
            });
        }

        private bool BeAValidImage(IFormFile? file)
        {
            if (file == null) return false;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            return allowedExtensions.Contains(extension);
        }
    }
    }
