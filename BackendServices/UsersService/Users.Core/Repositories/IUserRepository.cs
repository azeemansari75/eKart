using Users.Core.Entities;

namespace Users.Core.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser?> AddUser(ApplicationUser user);

    Task<ApplicationUser?> GetUserByEmail(string? email);

    Task<ApplicationUser?> GetUserById(Guid userId);

    Task<bool> DeleteUser(Guid userId);
}