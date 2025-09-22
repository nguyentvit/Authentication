namespace Application.Authentication.Commands.Logout
{
    public record LogoutCommand(string RefreshToken) : ICommand<LogoutResult>;
    public record LogoutResult(bool IsSuccess);
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh Token can not be empty");
        }
    }
}
