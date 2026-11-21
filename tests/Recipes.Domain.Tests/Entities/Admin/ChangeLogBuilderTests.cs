using System.Text.Json.Nodes;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Entities.Users;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Domain.Tests.Entities.Admin;

public class ChangeLogBuilderTests
{
    [Fact]
    public void Build_PreencheTodosOsCampos()
    {
        var entityUuid = Guid.CreateVersion7();
        var oldValue = new JsonObject { ["Name"] = "Antigo" };
        var newValue = new JsonObject { ["Name"] = "Novo" };

        var changeLog = ChangeLogBuilder.Build(Recipe.Type, entityUuid, ChangeLogChanges.UPDATE,
            "Recipe updated", oldValue, newValue);

        Assert.Equal(EntityType.RECIPE, changeLog.EntityType);
        Assert.Equal(entityUuid, changeLog.EntityUuid);
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Recipe updated", changeLog.Description);
        Assert.Same(oldValue, changeLog.OldValue);
        Assert.Same(newValue, changeLog.NewValue);
    }

    [Fact]
    public void ToJsonObject_IncluiOsCamposDaEntidade()
    {
        var recipe = new Recipe("Bolo", "Descricao", 5, 7, [], []);

        var json = ChangeLogBuilder.ToJsonObject(recipe);

        Assert.Equal("Bolo", json["Name"]?.GetValue<string>());
        Assert.Equal("Descricao", json["Description"]?.GetValue<string>());
        Assert.Equal(5, json["CategoryId"]?.GetValue<int>());
        Assert.Equal(7, json["UserId"]?.GetValue<int>());
        Assert.Equal(recipe.Uuid, json["Uuid"]?.GetValue<Guid>());
    }

    [Fact]
    public void ToJsonObject_IgnoraNavegacoesEColecoesDeEntidades()
    {
        var recipe = new Recipe(
            "Bolo", "Descricao", 5, 7,
            [new IngredientData(null, "Farinha", 200m, 1)],
            [new StepData(null, "Misturar", 1)]);

        var json = ChangeLogBuilder.ToJsonObject(recipe);

        Assert.False(json.ContainsKey(nameof(Recipe.Ingredients)));
        Assert.False(json.ContainsKey(nameof(Recipe.Steps)));
        Assert.False(json.ContainsKey(nameof(Recipe.User)));
        Assert.False(json.ContainsKey(nameof(Recipe.Category)));
        Assert.False(json.ContainsKey(nameof(Recipe.ChangeLogs)));
    }

    [Fact]
    public void ToJsonObject_GravaEnumComoTextoENaoExpoeCamposComJsonIgnore()
    {
        var user = new User("Felipe", "felipe@exemplo.com", "hash-secreto");

        var json = ChangeLogBuilder.ToJsonObject(user);

        Assert.Equal("USER", json["Role"]?.GetValue<string>());
        Assert.False(json.ContainsKey(nameof(User.PasswordHash)));
        Assert.False(json.ContainsKey(nameof(User.RefreshTokens)));
    }

    private sealed record IngredientData(int? Id, string Name, decimal Quantity, int UnitId) : IRecipeIngredientData;

    private sealed record StepData(int? Id, string Description, int Position) : IRecipeStepData;
}
