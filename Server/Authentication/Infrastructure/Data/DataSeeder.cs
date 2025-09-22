using Application.Interface.Repositories;
using BuildingBlocks.Constants;
using Domain.Identity.Models;
using Domain.UserAccess.Models;
using Domain.UserAccess.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Data
{
    public class DataSeeder(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IApplicationDbContext dbContext)
    {
        public async Task SeedAsync()
        {
            await EnsureRolesAsync();
            await EnsureAdminUserAsync();
        }
        private async Task EnsureRolesAsync()
        {
            string[] roles = [RoleConstant.ADMIN, RoleConstant.USER];


            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }
        private async Task EnsureAdminUserAsync()
        {
            string adminUserName = "admin";
            string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByNameAsync(adminUserName);
            if (adminUser == null)
            {
                var userId = UserId.Of(Guid.NewGuid());

                var newAdmin = new ApplicationUser
                {
                    UserName = adminUserName,
                    EmailConfirmed = true,
                    UserId = userId.Value
                };

                var result = await userManager.CreateAsync(newAdmin, adminPassword);
                if (result.Succeeded)
                {
                    var newUser = User.Of(userId, UserName.Of("Admin"));
                    dbContext.AppUsers.Add(newUser);

                    await Task.WhenAll(
                        userManager.AddToRoleAsync(newAdmin, RoleConstant.ADMIN),
                        dbContext.SaveChangesAsync()
                    );
                }
            }
        }
    }
}
