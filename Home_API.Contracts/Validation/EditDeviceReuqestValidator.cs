using FluentValidation;
using Home_API.Contracts.Models.Devices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Contracts.Validation
{
    internal class EditDeviceReuqestValidator : AbstractValidator<EditDeviceRequest>
    {
        public EditDeviceReuqestValidator()
        {
            RuleFor(x => x.NewName).NotEmpty();
            RuleFor(x => x.NewRoom).NotEmpty()
                .Must(BeSupported)
                .WithMessage($"Please choose one of the following locations: {string.Join(",", Values.ValidRooms)}");
        }

        private bool BeSupported(string location)
        {
            return Values.ValidRooms.Any(e => e == location);
        }
    }
}
