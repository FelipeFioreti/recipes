using System.Text.Json.Nodes;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Base;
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
            "Recipe updated", oldValue, newValue, 7);

        Assert.Equal(EntityType.RECIPE, changeLog.EntityType);
        Assert.Equal(entityUuid, changeLog.EntityUuid);
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Recipe updated", changeLog.Description);
        Assert.Same(oldValue, changeLog.OldValue);
        Assert.Same(newValue, changeLog.NewValue);
        Assert.Equal(7, changeLog.UserId);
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
    public void ToJsonObject_IncluiIngredientesEPassosDentroDaReceita()
    {
        var recipe = new Recipe(
            "Bolo", "Descricao", 5, 7,
            [new IngredientData(null, "Farinha", 200m, 1)],
            [new StepData(null, "Misturar", 1)]);

        var json = ChangeLogBuilder.ToJsonObject(recipe);

        var ingredient = Assert.Single(json[nameof(Recipe.Ingredients)]!.AsArray())!.AsObject();
        Assert.Equal("Farinha", ingredient["Name"]?.GetValue<string>());
        Assert.Equal(200m, ingredient["Quantity"]?.GetValue<decimal>());
        Assert.Equal(1, ingredient["UnitId"]?.GetValue<int>());
        Assert.False(ingredient.ContainsKey(nameof(Ingredient.Recipe)));
        Assert.False(ingredient.ContainsKey(nameof(Ingredient.Unit)));

        var step = Assert.Single(json[nameof(Recipe.Steps)]!.AsArray())!.AsObject();
        Assert.Equal("Misturar", step["Description"]?.GetValue<string>());
        Assert.False(step.ContainsKey(nameof(Step.Recipe)));
    }

    [Fact]
    public void ToJsonObject_IgnoraNavegacoesParaOutrasEntidades()
    {
        var recipe = new Recipe("Bolo", "Descricao", 5, 7, [], []);
        var category = new Category("Doces");

        var recipeJson = ChangeLogBuilder.ToJsonObject(recipe);
        var categoryJson = ChangeLogBuilder.ToJsonObject(category);

        Assert.False(recipeJson.ContainsKey(nameof(Recipe.User)));
        Assert.False(recipeJson.ContainsKey(nameof(Recipe.Category)));
        Assert.False(recipeJson.ContainsKey(nameof(Recipe.ChangeLogs)));
        Assert.False(categoryJson.ContainsKey(nameof(Category.Recipes)));
        Assert.False(categoryJson.ContainsKey(nameof(Category.ChangeLogs)));
    }

    [Fact]
    public void ToJsonObject_GravaEnumComoTextoENaoExpoeCamposComJsonIgnore()
    {
        var user = new User("Felipe", "felipe@exemplo.com", "hash-secreto");

        var json = ChangeLogBuilder.ToJsonObject(user);

        Assert.Equal("USER", json["Role"]?.GetValue<string>());
        Assert.False(json.ContainsKey(nameof(User.PasswordHash)));
        Assert.False(json.ContainsKey(nameof(User.Recipes)));
        Assert.False(json.ContainsKey(nameof(User.RefreshTokens)));
        Assert.False(json.ContainsKey(nameof(User.PasswordResetTokens)));
        Assert.False(json.ContainsKey(nameof(User.ChangeLogs)));
    }

    [Fact]
    public void ToJsonObject_QuandoNavegacaoFormaCiclo_GravaNullEmVezDeLancarExcecao()
    {
        var entidade = new EntidadeComCiclo();
        entidade.Outra = entidade;

        var json = ChangeLogBuilder.ToJsonObject(entidade);

        Assert.True(json.ContainsKey(nameof(EntidadeComCiclo.Outra)));
        Assert.Null(json[nameof(EntidadeComCiclo.Outra)]);
    }

    private sealed class EntidadeComCiclo : BaseEntity
    {
        public EntidadeComCiclo? Outra { get; set; }
    }

    private sealed record IngredientData(int? Id, string Name, decimal Quantity, int UnitId) : IRecipeIngredientData;

    private sealed record StepData(int? Id, string Description, int Position) : IRecipeStepData;
}
