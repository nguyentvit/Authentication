using Application.Authentication.Exceptions;
using Application.Interface.Repositories;
using BuildingBlocks.Constants;
using Domain.Identity.Models;
using Domain.UserAccess.Models;
using Domain.UserAccess.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Application.Authentication.Commands.Register
{
    public class RegisterHandler(IApplicationDbContext dbContext, UserManager<ApplicationUser> userManager) : ICommandHandler<RegisterCommand, RegisterResult>
    {
        public async Task<RegisterResult> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            if (await userManager.FindByNameAsync(command.UserName) != null)
                throw new IdentityBadRequestException("Duplicate");

            var user = User.Of(UserId.Of(Guid.NewGuid()), UserName.Of(command.UserName));
            var userAccount = new ApplicationUser
            {
                UserName = command.UserName,
                EmailConfirmed = true,
                UserId = user.Id.Value
            };

            var result = await userManager.CreateAsync(userAccount, command.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new IdentityBadRequestException(errors);
            }

            dbContext.AppUsers.Add(user);

            var role = command.IsAdmin ? RoleConstant.ADMIN : RoleConstant.USER;

            await userManager.AddToRoleAsync(userAccount, role);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new RegisterResult(true);
        }
    }
}
