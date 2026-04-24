using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Models;

namespace UserManagementAPI.DTOs;

public sealed class UserUpdateRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot be longer than 150 characters.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Role is required.")]
    public UserRole? Role { get; init; }

    [Phone(ErrorMessage = "Phone number format is invalid.")]
    [StringLength(25, ErrorMessage = "Phone number cannot be longer than 25 characters.")]
    public string? PhoneNumber { get; init; }

    public bool IsActive { get; init; } = true;
}
