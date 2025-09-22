using Application.Authentication.Commands.RefreshToken;

namespace API.Endpoints.Authentication
{
    public record RefreshTokenRequest(string RefreshToken);
    public class RefreshToken : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/identity/refresh", async (ISender sender, RefreshTokenRequest request) =>
            {
                var command = new RefreshTokenCommand(request.RefreshToken);

                var response = await sender.Send(command);

                return Results.Ok(response);
            });
        }
    }
}
