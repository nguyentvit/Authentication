using BuildingBlocks.Abstractions;
using Domain.UserAccess.ValueObjects;

namespace Domain.UserAccess.Models
{
    public class User : Aggregate<UserId>
    {
        public UserName UserName { get; private set; } = default!;
        private User() { }
        private User(UserId id, UserName userName)
        {
            Id = id;
            UserName = userName;
        }
        public static User Of(UserId userId, UserName userName)
        {
            return new User(userId, userName);
        }
    }
}
