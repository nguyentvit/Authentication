using Domain.Identity.Models;
using Domain.UserAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Interface.Repositories
{
    public interface IApplicationDbContext
    {
        DbSet<ApplicationUser> ApplicationUsers { get; }
        DbSet<User> AppUsers { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
