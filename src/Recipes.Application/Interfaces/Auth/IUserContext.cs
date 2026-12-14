namespace Recipes.Application.Interfaces.Auth;

public interface IUserContext
{
    int GetUserId();
    int? GetUserIdOrNull();
    bool IsAdmin();
}
