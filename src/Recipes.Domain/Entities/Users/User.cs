using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Entities.Token;

namespace Recipes.Domain.Entities.Users;

public class User : BaseEntity, IChangeLogEntity
{
    public static EntityType Type => EntityType.USER;

    public User()
    {
    }

    public User(string name, string email, string passwordHash)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = Roles.USER;
    }

    public string Name { get; private set; } = string.Empty;

    [JsonIgnore]
    public string Email { get; private set; } = string.Empty;

    [JsonIgnore]
    public string PasswordHash { get; private set; } = string.Empty;

    public Roles Role { get; private set; }

    [JsonIgnore] public ICollection<Recipe>? Recipes { get; init; } = new List<Recipe>();
    [JsonIgnore] public ICollection<RefreshToken>? RefreshTokens { get; init; } = new List<RefreshToken>();
    [JsonIgnore] public ICollection<PasswordResetToken>? PasswordResetTokens { get; init; } = new List<PasswordResetToken>();

    [JsonIgnore] [NotMapped] public ICollection<ChangeLog> ChangeLogs { get; } = [];

    public void Update(string name)
    {
        Name = name;
    }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
