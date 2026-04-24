using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    Task<IReadOnlyCollection<User>> GetAllAsync(
        string? search,
        UserRole? role,
        bool? isActive,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<User> CreateAsync(User user, CancellationToken cancellationToken = default);

    Task<User?> UpdateAsync(int id, User user, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
