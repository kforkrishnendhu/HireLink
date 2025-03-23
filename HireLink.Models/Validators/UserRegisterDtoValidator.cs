using System.Text.RegularExpressions;

namespace HireLink.Models.Validators
{
	public class UserRegisterDtoValidator : AbstractValidator<UserRegisterDto>
    {
		public UserRegisterDtoValidator()
		{
            RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full Name is required")
            .MaximumLength(100).WithMessage("Full Name cannot exceed 100 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
                .Must(HasUpperCase).WithMessage("Password must contain at least one uppercase letter")
                .Must(HasLowerCase).WithMessage("Password must contain at least one lowercase letter")
                .Must(HasDigit).WithMessage("Password must contain at least one number")
                .Must(HasSpecialCharacter).WithMessage("Password must contain at least one special character (!@#$%^&* etc.)");


            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("Passwords do not match");

        }

        private bool HasUpperCase(string password) => Regex.IsMatch(password, @"[A-Z]");
        private bool HasLowerCase(string password) => Regex.IsMatch(password, @"[a-z]");
        private bool HasDigit(string password) => Regex.IsMatch(password, @"\d");
        private bool HasSpecialCharacter(string password) => Regex.IsMatch(password, @"[!@#$%^&*(),.?""':{}|<>]");

    }
}

