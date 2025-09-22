using Microsoft.Extensions.Configuration;

namespace Application.Authentication.Commands.Logout
{
    public class LogoutHandler(IConfiguration configuration, IHttpClientFactory httpClientFactory) : ICommandHandler<LogoutCommand, LogoutResult>
    {
        public async Task<LogoutResult> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
            var url = GetIdentityServerUrl(configuration);
            var client = httpClientFactory.CreateClient();

            var token = new HttpRequestMessage(HttpMethod.Post, $"{url}connect/revocation")
            {
                Content = new FormUrlEncodedContent(
                [   new KeyValuePair<string, string>("client_id", "magic"),
                new KeyValuePair<string, string>("client_secret", "secret"),
                new KeyValuePair<string, string>("token", command.RefreshToken),
                new KeyValuePair<string, string>("token_type_hint", "refresh_token")
                ])
            };

            var tokenResponse = await client.SendAsync(token, cancellationToken);
            if (!tokenResponse.IsSuccessStatusCode)
            {
                throw new InvalidOperationException();
            }

            return new LogoutResult(true);
        }
        private static string GetIdentityServerUrl(IConfiguration configuration)
        {
            return configuration["ASPNETCORE_ENVIRONMENT"] switch
            {
                "Development" => "http://localhost:5180/",
                "Production" => configuration["IdentityServer:Url"] ?? throw new InvalidOperationException(),
                _ => throw new InvalidOperationException()
            };
        }
    }
}
