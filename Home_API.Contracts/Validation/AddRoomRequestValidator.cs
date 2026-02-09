using FluentValidation;
using Home_API.Contracts.Models.Rooms;
using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Contracts.Validation
{
    internal class AddRoomRequestValidator : AbstractValidator<AddRoomRequest>
    {
        public AddRoomRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Area).NotEmpty();
            RuleFor(x => x.Voltage).NotEmpty();
            RuleFor(x => x.GasConnected).NotEmpty();
        }
    }
}
