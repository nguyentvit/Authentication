using Application.Authentication.Commands.Login;
using Application.Authentication.Exceptions;
using Domain.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace Application.UnitTest.Authentication
{
    public class LoginCommandTest
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
        private readonly LoginHandler _handler;

        private static readonly LoginCommand Command = new("nguyentv", ",Nguyenqb242,");

        public LoginCommandTest()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
            _configurationMock = new Mock<IConfiguration>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();

            _handler = new LoginHandler(_userManagerMock.Object, _configurationMock.Object, _httpClientFactoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnLoginResult_WhenValid()
        {
            // Arrange
            var user = new ApplicationUser { UserName = Command.UserName };
            var tokenResult = new TokenResult("access-token", "refresh-token", 3600, "Bearer", "id-token", "subid");

            _userManagerMock.Setup(x => x.FindByNameAsync(Command.UserName)).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });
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
            Assert.Equal("refresh-token", result.RefreshToken);
            Assert.Equal("Bearer", result.TokenType);
            Assert.Equal("id-token", result.IdToken);
            Assert.Equal("Admin", result.Role);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            _userManagerMock.Setup(x => x.FindByNameAsync(Command.UserName)).ReturnsAsync((ApplicationUser)null!);

            // Act
            var act = async () => await _handler.Handle(Command, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<IdentityBadRequestException>(act);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenTokenRequestFails()
        {
            // Arrange
            var user = new ApplicationUser { UserName = Command.UserName };
            _userManagerMock.Setup(x => x.FindByNameAsync(Command.UserName)).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });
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