using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace EFitness.Application.Modules.Notifications.Commands.SendToToken
{
    public sealed class SendNotificationToTokenCommandValidator : AbstractValidator<SendNotificationToTokenCommand>
    {
        public SendNotificationToTokenCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Token is required.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title must be <= 100 characters.");

            RuleFor(x => x.Body)
                .NotEmpty().WithMessage("Body is required.")
                .MaximumLength(500).WithMessage("Body must be <= 500 characters.");
        }
    }
}


