using Application.Authentication.Commands.Logout;

namespace API.Endpoints.Authentication
{
    public record LogoutRequest(string RefreshToken);
    public class Logout : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/identity/logout", async (ISender sender, LogoutRequest request) =>
            {
                var command = new LogoutCommand(request.RefreshToken);

                var response = await sender.Send(command);

                return Results.Ok(response);
            });
        }
    }
}
