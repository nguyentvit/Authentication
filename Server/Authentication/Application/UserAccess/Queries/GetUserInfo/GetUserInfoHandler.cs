using Application.Interface.Repositories;
using Application.UserAccess.Exceptions;
using Domain.UserAccess.ValueObjects;

namespace Application.UserAccess.Queries.GetUserInfo
{
    public class GetUserInfoHandler(IApplicationDbContext dbContext) : IQueryHandler<GetUserInfoQuery, GetUserInfoResult>
    {
        public async Task<GetUserInfoResult> Handle(GetUserInfoQuery query, CancellationToken cancellationToken)
        {
            var userId = UserId.Of(query.UserId);
            var user = await dbContext.AppUsers.FindAsync([userId], cancellationToken);
            if (user == null)
                throw new UserNotFoundException(query.UserId);

            return new GetUserInfoResult(userId.Value, user.UserName.Value);
        }
    }
}
