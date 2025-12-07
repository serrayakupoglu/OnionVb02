using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.OrderDetailCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.ValidatorStructor.Validators
{
    public class OrderDetailValidator : AbstractValidator<CreateOrderDetailCommand>
    {
        public OrderDetailValidator()
        {
            RuleFor(x => x.OrderId)
           .GreaterThan(0);

            RuleFor(x => x.ProductId)
                .GreaterThan(0);
        }
    }
}
