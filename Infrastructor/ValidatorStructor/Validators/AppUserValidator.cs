using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.AppUserCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OnionVb02.ValidatorStructor.Validators
{
    public class AppUserValidator : AbstractValidator<CreateAppUserCommand>
    {
        public AppUserValidator()
        {
            RuleFor(x => x.UserName)
           .NotEmpty().WithMessage("Kullanıcı adı boş olamaz.")
           .MinimumLength(3);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6);

        }

    }
}
