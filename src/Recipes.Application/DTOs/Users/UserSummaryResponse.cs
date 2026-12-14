using Recipes.Domain.Entities.Users;

namespace Recipes.Application.DTOs.Users;

public record UserSummaryResponse
{
    public UserSummaryResponse(User user)
    {
        Id = user.Id;
        Name = user.Name;
    }

    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
