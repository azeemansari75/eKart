using Dapper;
using Users.Core.Entities;
using Users.Core.Repositories;
using Users.Infrastructure.DbContext;

namespace Users.Infrastructure.Implementations;

public class UserRepository : IUserRepository
{
    private readonly DapperDbContext _dbContext;

    public UserRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Add new user
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        if (user.UserId == Guid.Empty)
        {
            user.UserId = Guid.NewGuid();
        }

        const string query = """
            INSERT INTO public."Users"
            ("UserId", "Email", "PasswordHash", "PersonName", "Gender")
            VALUES
            (@UserId, @Email, @PasswordHash, @PersonName, @Gender);
            """;

        using var connection = _dbContext.CreateConnection();

        var rowsAffected = await connection.ExecuteAsync(query, user);

        return rowsAffected > 0 ? user : null;
    }

    // Get user by email
    public async Task<ApplicationUser?> GetUserByEmail(string? email)
    {
        const string query = """
            SELECT *
            FROM public."Users"
            WHERE "Email" = @Email;
            """;

        using var connection = _dbContext.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<ApplicationUser>(
            query,
            new { Email = email }
        );
    }

    // Get user by ID
    public async Task<ApplicationUser?> GetUserById(Guid userId)
    {
        const string query = """
            SELECT *
            FROM public."Users"
            WHERE "UserId" = @UserId;
            """;

        using var connection = _dbContext.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<ApplicationUser>(
            query,
            new { UserId = userId }
        );
    }

    // Delete user
    public async Task<bool> DeleteUser(Guid userId)
    {
        const string query = """
            DELETE FROM public."Users"
            WHERE "UserId" = @UserId;
            """;

        using var connection = _dbContext.CreateConnection();

        var rowsAffected = await connection.ExecuteAsync(
            query,
            new { UserId = userId }
        );

        return rowsAffected > 0;
    }
}