namespace Application.Authentication.Commands.Register
{
    public record RegisterCommand(string UserName, string Password, bool IsAdmin) : ICommand<RegisterResult>;
    public record RegisterResult(bool IsSuccess);
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(6).WithMessage("Username must be at least 3 characters long.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");

        }
    }
}
