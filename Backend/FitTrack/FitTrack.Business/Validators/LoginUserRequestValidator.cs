using FitTrack.Business.DTOs.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.Validators
{
    public class LoginUserRequestValidator : AbstractValidator<LoginUserRequest>
    {

        public LoginUserRequestValidator()
        {
            // Email Rules
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email is required.");


            // Password Rules
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");
        }

    }
}
