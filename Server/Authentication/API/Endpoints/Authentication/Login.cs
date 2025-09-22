using Application.Authentication.Commands.Login;

namespace API.Endpoints.Authentication
{
    public record LoginRequest(string UserName, string Password);
    public class Login : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/identity/login", async (ISender sender, LoginRequest request) =>
            {
                var command = new LoginCommand(request.UserName, request.Password);

                var response = await sender.Send(command);

                return Results.Ok(response);
            });
        }
    }
}
