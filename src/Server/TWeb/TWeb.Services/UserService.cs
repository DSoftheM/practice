using Microsoft.AspNetCore.Http;
using TWeb.Models;
using TWeb.Storage;

namespace TWeb.Services;

public class UserService(AppDbContext dbContext, IHttpContextAccessor httpContextAccessor)
{
    public Guid UserId => httpContextAccessor.GetUserId();
    
    public async Task<User?> GetCurrentUser()
    {
        return await dbContext.Users.FindAsync(UserId);
    }
}