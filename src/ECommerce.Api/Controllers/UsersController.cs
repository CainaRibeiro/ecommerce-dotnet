namespace ECommerce.Api.Controllers;

using ECommerce.Api.Contracts.Users.ConsultProfile;
using ECommerce.Api.Services.CurrentUser;
using ECommerce.Application.Users.Interfaces;
using ECommerce.Application.Users.UseCases.ConsultProfile;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/users")]
public class UsersController(IConsultProfileHandler consultProfile, ICurrentUser currentUser) : ControllerBase
{
    private readonly IConsultProfileHandler _consultProfile = consultProfile;
    private readonly ICurrentUser _currentUser = currentUser;

    [HttpGet("me")]
    public async Task<IActionResult> ConsultProfile()
    {
        var command = new ConsultProfileCommand(_currentUser.UserId);

        var result = await _consultProfile.ExecuteAsync(command);

        var response = new ConsultProfileResponse(
            Id: result.Id,
            Name: result.Name,
            Email: result.Email,
            Role: result.Role.ToString(),
            Status: result.Status.ToString()
        );

        return Ok(response);
    }
}