using System.Security.Claims;
using Recipes.Application.Interfaces.Auth;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Exceptions;

namespace Recipes.Infrastructure.Security;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public int GetUserId()
    {
        EnsureAuthenticated();

        var claimValue = Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(claimValue, out var userId)
            ? userId
            : throw new UnauthorizedException("Authenticated user id claim is missing.");
    }

    public int? GetUserIdOrNull()
    {
        return IsAuthenticated() ? GetUserId() : null;
    }

    public bool IsAdmin()
    {
        EnsureAuthenticated();

        return Principal?.IsInRole(nameof(Roles.ADMIN)) == true;
    }

    private bool IsAuthenticated()
    {
        return Principal?.Identity?.IsAuthenticated == true;
    }

    private void EnsureAuthenticated()
    {
        if (!IsAuthenticated())
            throw new UnauthorizedException("User is not authenticated.");
    }
}
