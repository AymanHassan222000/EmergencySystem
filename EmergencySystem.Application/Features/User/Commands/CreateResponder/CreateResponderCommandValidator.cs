using EmergencySystem.Application.Features.Authentication.Commands.Register;
using EmergencySystem.Application.Interfaces;
using FluentValidation;

namespace EmergencySystem.Application.Features.User.Commands.CreateResponder;

public sealed class CreateResponderCommandValidator : AbstractValidator<CreateResponderCommand>
{

    public CreateResponderCommandValidator(IUserRepository userRepo)
    {
        // Username Validation
        RuleFor(r => r.UserName)
            .NotEmpty()
            .WithMessage("Username is required.")
            .MinimumLength(3)
            .WithMessage("Username must be at least 3 characters long.")
            .MaximumLength(50)
            .WithMessage("Username cannot exceed 50 characters.");

        // Email Validtion
        RuleFor(r => r.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Invalid email format.")
            .MaximumLength(200)
            .WithMessage("Email cannot exceed 200 characters.");

        // Check if email or username is not exist before.
        RuleFor(x => x)
            .CustomAsync(async (request, context, ct) =>
            {
                var emailExists = await userRepo.EmailExists(request.Email, ct);
                var userNameExists = await userRepo.UserNameExists(request.UserName, ct);

                if (emailExists)
                {
                    context.AddFailure(
                        nameof(RegisterCommand.Email),
                        "Email already exists");
                }

                if (userNameExists)
                {
                    context.AddFailure(
                        nameof(RegisterCommand.UserName),
                        "Username already exists");
                }

            });

        // Password Validation
        RuleFor(r => r.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters long.");

        RuleFor(r => r.ConfirmPassword)
            .Equal(r => r.Password)
            .WithMessage("Passwords do not match.");

        // Badge Number Validation
        RuleFor(r => r.BadgeNumber)
            .NotEmpty()
            .MinimumLength(2)
            .WithMessage("Badge Number must be at least 2 characters long.")
            .MaximumLength(255)
            .WithMessage("Badge Number cannot exceet 255 characters.");

            

    }
}
