namespace ECommerce.Api.Services.CurrentUser;

using Microsoft.AspNetCore.Http;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId => Guid.Parse(httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value ?? throw new UnauthorizedAccessException("User is not authenticated."));
}