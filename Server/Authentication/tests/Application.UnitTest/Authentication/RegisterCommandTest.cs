using Application.Authentication.Commands.Register;
using Application.Authentication.Exceptions;
using Application.Interface.Repositories;
using Domain.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace Application.UnitTest.Authentication
{
    public class RegisterCommandTest
    {
        private readonly Mock<IApplicationDbContext> _dbContextMock;
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly RegisterHandler _handler;

        private static readonly RegisterCommand Command = new("nguyentv", ",Nguyenqb242,", true);

        public RegisterCommandTest()
        {
            _dbContextMock = new Mock<IApplicationDbContext>();

            var store = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _handler = new RegisterHandler(_dbContextMock.Object, _userManagerMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserAlreadyExists()
        {
            // Arrange
            var existingUser = new ApplicationUser { UserName = Command.UserName };
            _userManagerMock.Setup(x => x.FindByNameAsync(Command.UserName)).ReturnsAsync(existingUser);

            // Act
            var act = async () => await _handler.Handle(Command, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<IdentityBadRequestException>(act);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenCreateFails()
        {
            // Arrange
            _userManagerMock.Setup(x => x.FindByNameAsync(Command.UserName)).ReturnsAsync((ApplicationUser)null!);
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), Command.Password))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Invalid password" }));

            // Act
            var act = async () => await _handler.Handle(Command, CancellationToken.None);

            // Assert
            var ex = await Assert.ThrowsAsync<IdentityBadRequestException>(act);
            Assert.Contains("Invalid password", ex.Message);
        }
    }
}