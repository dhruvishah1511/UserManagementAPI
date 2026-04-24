using System.Collections.Concurrent;
using UserManagementAPI.Exceptions;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class UserService : IUserService
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private readonly object _syncRoot = new();
    private int _currentId;

    public UserService()
    {
        SeedUsers();
    }

    public Task<IReadOnlyCollection<User>> GetAllAsync(
        string? search,
        UserRole? role,
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IEnumerable<User> query = _users.Values;

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(user =>
                user.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                user.Email.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (role.HasValue)
        {
            query = query.Where(user => user.Role == role.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(user => user.IsActive == isActive.Value);
        }

        var results = query
            .OrderBy(user => user.Id)
            .Select(Clone)
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<User>>(results);
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            _users.TryGetValue(id, out var user)
                ? Clone(user)
                : null);
    }

    public Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncRoot)
        {
            EnsureEmailIsUnique(user.Email);

            var createdUser = Clone(user);
            createdUser.Id = Interlocked.Increment(ref _currentId);
            createdUser.CreatedAt = DateTimeOffset.UtcNow;
            createdUser.UpdatedAt = null;

            if (!_users.TryAdd(createdUser.Id, Clone(createdUser)))
            {
                throw new InvalidOperationException("The user could not be created.");
            }

            return Task.FromResult(Clone(createdUser));
        }
    }

    public Task<User?> UpdateAsync(int id, User user, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncRoot)
        {
            if (!_users.TryGetValue(id, out var existingUser))
            {
                return Task.FromResult<User?>(null);
            }

            EnsureEmailIsUnique(user.Email, id);

            var updatedUser = new User
            {
                Id = existingUser.Id,
                Name = user.Name.Trim(),
                Email = user.Email.Trim(),
                Role = user.Role,
                PhoneNumber = NormalizePhone(user.PhoneNumber),
                IsActive = user.IsActive,
                CreatedAt = existingUser.CreatedAt,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            _users[id] = Clone(updatedUser);
            return Task.FromResult<User?>(Clone(updatedUser));
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_users.TryRemove(id, out _));
    }

    private void SeedUsers()
    {
        var seedUsers = new[]
        {
            new User
            {
                Id = 1,
                Name = "Ava Thompson",
                Email = "ava.thompson@techhive.com",
                Role = UserRole.Admin,
                PhoneNumber = "+1-555-0101",
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-14)
            },
            new User
            {
                Id = 2,
                Name = "Daniel Kim",
                Email = "daniel.kim@techhive.com",
                Role = UserRole.Manager,
                PhoneNumber = "+1-555-0102",
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-9)
            },
            new User
            {
                Id = 3,
                Name = "Priya Shah",
                Email = "priya.shah@techhive.com",
                Role = UserRole.User,
                PhoneNumber = "+1-555-0103",
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-4)
            }
        };

        foreach (var user in seedUsers)
        {
            _users[user.Id] = Clone(user);
        }

        _currentId = seedUsers.Max(user => user.Id);
    }

    private void EnsureEmailIsUnique(string email, int? excludedUserId = null)
    {
        var normalizedEmail = email.Trim();

        var duplicateExists = _users.Values.Any(existingUser =>
            existingUser.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
            (!excludedUserId.HasValue || existingUser.Id != excludedUserId.Value));

        if (duplicateExists)
        {
            throw new DuplicateEmailException(normalizedEmail);
        }
    }

    private static User Clone(User user)
    {
        return new User
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    private static string? NormalizePhone(string? phoneNumber)
    {
        return string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();
    }
}
