using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wonga.Users.Application.Users.Commands.CreateUser;
using Wonga.Users.Application.Users.Queries.GetUserById;

namespace Wonga.Users.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender) => _sender = sender;

    /// <summary>Create a user profile. Called internally by Auth Service on register.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateUserResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken ct)
    {
        try
        {
            var command = new CreateUserCommand(request.Id, request.FirstName, request.LastName, request.Email);
            var result = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(GetUserById), new { id = result.UserId }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
        }
    }

    /// <summary>Get the authenticated user's details.</summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(UserDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken ct)
    {
        // Ensure the authenticated user can only access their own profile
        var requestingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (requestingUserId is null || requestingUserId != id.ToString())
            return Forbid();

        try
        {
            var query = new GetUserByIdQuery(id);
            var result = await _sender.Send(query, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}

public sealed record CreateUserRequest(
    Guid Id,
    string FirstName,
    string LastName,
    string Email);
