using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.ProductCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.ValidatorStructor.Validators
{
    public class ProductValidator : AbstractValidator<CreateProductCommand>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName)
           .NotEmpty()
           .MaximumLength(100);

            RuleFor(x => x.ListPrice)
                .GreaterThan(0).WithMessage("Fiyat sıfırdan büyük olmalıdır.");
        }
    }
}
