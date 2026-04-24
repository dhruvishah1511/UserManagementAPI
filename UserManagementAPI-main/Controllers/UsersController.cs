using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<User>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<User>>> GetUsers(
        [FromQuery] string? search,
        [FromQuery] UserRole? role,
        [FromQuery] bool? isActive,
        CancellationToken cancellationToken)
    {
        var users = await _userService.GetAllAsync(search, role, isActive, cancellationToken);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<User>> GetUserById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(ApiErrorResponse.Create(
                "Invalid user id.",
                "User id must be greater than zero.",
                StatusCodes.Status400BadRequest,
                HttpContext.TraceIdentifier));
        }

        var user = await _userService.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound(ApiErrorResponse.Create(
                "User not found.",
                $"No user with id {id} was found.",
                StatusCodes.Status404NotFound,
                HttpContext.TraceIdentifier));
        }

        return Ok(user);
    }

    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<User>> CreateUser(
        [FromBody] UserCreateRequest request,
        CancellationToken cancellationToken)
    {
        var createdUser = await _userService.CreateAsync(
            MapToUser(request),
            cancellationToken);

        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<User>> UpdateUser(
        int id,
        [FromBody] UserUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(ApiErrorResponse.Create(
                "Invalid user id.",
                "User id must be greater than zero.",
                StatusCodes.Status400BadRequest,
                HttpContext.TraceIdentifier));
        }

        var updatedUser = await _userService.UpdateAsync(
            id,
            MapToUser(request),
            cancellationToken);

        if (updatedUser is null)
        {
            return NotFound(ApiErrorResponse.Create(
                "User not found.",
                $"No user with id {id} was found.",
                StatusCodes.Status404NotFound,
                HttpContext.TraceIdentifier));
        }

        return Ok(updatedUser);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(ApiErrorResponse.Create(
                "Invalid user id.",
                "User id must be greater than zero.",
                StatusCodes.Status400BadRequest,
                HttpContext.TraceIdentifier));
        }

        var deleted = await _userService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(ApiErrorResponse.Create(
                "User not found.",
                $"No user with id {id} was found.",
                StatusCodes.Status404NotFound,
                HttpContext.TraceIdentifier));
        }

        return NoContent();
    }

    private static User MapToUser(UserCreateRequest request)
    {
        return new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Role = request.Role!.Value,
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            IsActive = request.IsActive
        };
    }

    private static User MapToUser(UserUpdateRequest request)
    {
        return new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Role = request.Role!.Value,
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            IsActive = request.IsActive
        };
    }
}
