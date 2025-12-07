using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.AppUserProfileCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.ValidatorStructor.Validators
{
    public class AppUserProfileValidator : AbstractValidator<CreateAppUserProfileCommand>
    {
        public AppUserProfileValidator()
        {
            RuleFor(x => x.FirstName)
           .NotEmpty().WithMessage("Ad boş olamaz.")
           .MaximumLength(50);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad boş olamaz.")
                .MaximumLength(50);
        }
    }
}
