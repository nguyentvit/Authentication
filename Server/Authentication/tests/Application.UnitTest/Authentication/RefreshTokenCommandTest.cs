using Application.Authentication.Commands.RefreshToken;
using Application.Authentication.Exceptions;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace Application.UnitTest.Authentication
{
    public class RefreshTokenCommandTest
    {
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
        private readonly RefreshTokenHandler _handler;

        private static readonly RefreshTokenCommand Command = new("sample-refresh-token");

        public RefreshTokenCommandTest()
        {
            _configurationMock = new Mock<IConfiguration>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _handler = new RefreshTokenHandler(_configurationMock.Object, _httpClientFactoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnResult_WhenTokenIsValid()
        {
            // Arrange
            var tokenResult = new TokenResult("access-token", "new-refresh-token", 3600, "Bearer", "id-token", "subid");

            _configurationMock.Setup(x => x["ASPNETCORE_ENVIRONMENT"]).Returns("Development");

            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(tokenResult), Encoding.UTF8, "application/json")
                });

            var httpClient = new HttpClient(handlerMock.Object);
            _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(httpClient);

            // Act
            var result = await _handler.Handle(Command, CancellationToken.None);

            // Assert
            Assert.Equal("access-token", result.AccessToken);
            Assert.Equal("new-refresh-token", result.RefreshToken);
            Assert.Equal("Bearer", result.TokenType);
            Assert.Equal("id-token", result.IdToken);
            Assert.Equal(3600, result.ExpiresIn);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenTokenRequestFails()
        {
            // Arrange
            _configurationMock.Setup(x => x["ASPNETCORE_ENVIRONMENT"]).Returns("Development");

            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest
                });

            var httpClient = new HttpClient(handlerMock.Object);
            _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(httpClient);

            // Act
            var act = async () => await _handler.Handle(Command, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<IdentityBadRequestException>(act);
        }
    }
}