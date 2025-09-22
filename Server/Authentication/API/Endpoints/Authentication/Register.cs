using Application.Authentication.Commands.Register;

namespace API.Endpoints.Authentication
{
    public record RegisterRequest(string UserName, string Password, bool IsAdmin);
    public class Register : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/identity/register", async (ISender sender, RegisterRequest request) =>
            {
                var command = new RegisterCommand(request.UserName, request.Password, request.IsAdmin);

                var response = await sender.Send(command);

                return Results.Ok(response);
            });
        }
    }
}
