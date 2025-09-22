using Application.Interface.Repositories;
using Application.UserAccess.Exceptions;
using Application.UserAccess.Queries.GetUserInfo;
using Domain.UserAccess.Models;
using Domain.UserAccess.ValueObjects;
using Moq;

namespace Application.UnitTest.UserAccess
{
    public class GetUserInfoQueryTest
    {
        private readonly Mock<IApplicationDbContext> _dbContextMock;
        private readonly GetUserInfoHandler _handler;

        public GetUserInfoQueryTest()
        {
            _dbContextMock = new Mock<IApplicationDbContext>();
            _handler = new GetUserInfoHandler(_dbContextMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnUserInfo_WhenUserExists()
        {
            // Arrange
            var userId = UserId.Of(Guid.NewGuid());
            var query = new GetUserInfoQuery(userId.Value);

            var user = User.Of(userId, UserName.Of("nguyentv"));

            _dbContextMock.Setup(x => x.AppUsers.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Equal(userId.Value, result.Id);
            Assert.Equal("nguyentv", result.UserName);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var userId = UserId.Of(Guid.NewGuid());
            var query = new GetUserInfoQuery(userId.Value);

            _dbContextMock.Setup(x => x.AppUsers.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((User)null!);

            // Act
            var act = async () => await _handler.Handle(query, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<UserNotFoundException>(act);
        }
    }
}