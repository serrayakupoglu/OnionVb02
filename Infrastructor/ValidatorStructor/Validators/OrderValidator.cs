using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.OrderCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.ValidatorStructor.Validators
{
    public class OrderValidator : AbstractValidator<CreateOrderCommand>
    {
        public OrderValidator()
        {
            RuleFor(x => x.ShippingAddress)
            .NotEmpty()
            .MaximumLength(200);
        }
    }
}
