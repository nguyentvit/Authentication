using Application.Authentication.Exceptions;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Application.Authentication.Commands.RefreshToken
{
    public class RefreshTokenHandler(IConfiguration configuration, IHttpClientFactory httpClientFactory) : ICommandHandler<RefreshTokenCommand, RefreshTokenResult>
    {
        public async Task<RefreshTokenResult> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var url = GetIdentityServerUrl(configuration);

            var refreshToken = command.RefreshToken;

            var client = httpClientFactory.CreateClient();
            var token = new HttpRequestMessage(HttpMethod.Post, $"{url}connect/token")
            {
                Content = new FormUrlEncodedContent(
                [
                    new KeyValuePair<string, string>("client_id", "magic"),
                    new KeyValuePair<string, string>("client_secret", "secret"),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("refresh_token", refreshToken)
                ])
            };
            var tokenResponse = await client.SendAsync(token, cancellationToken);
            if (!tokenResponse.IsSuccessStatusCode)
            {
                throw new IdentityBadRequestException("Invalid grand");
            }

            var tokenContent = await tokenResponse.Content.ReadAsStringAsync();
            var tokenResult = JsonConvert.DeserializeObject<TokenResult>(tokenContent);
            RefreshTokenResult result = new(tokenResult!.AccessToken, tokenResult.RefreshToken, tokenResult.ExpiresIn, tokenResult.TokenType, tokenResult.IdToken);

            return result;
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
