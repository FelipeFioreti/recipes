using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Services.Recipes;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Tests.Services.Recipes;

public class IngredientServiceTests
{
    private const int UserId = 7;
    private const int RecipeId = 5;

    private readonly IChangeLogService _changeLogService = Substitute.For<IChangeLogService>();
    private readonly IIngredientRepository _ingredientRepository = Substitute.For<IIngredientRepository>();
    private readonly IRecipeRepository _recipeRepository = Substitute.For<IRecipeRepository>();
    private readonly IngredientService _service;
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();

    public IngredientServiceTests()
    {
        _userContext.GetUserId().Returns(UserId);
        _service = new IngredientService(_ingredientRepository, _recipeRepository, _changeLogService, _userContext,
            NullLogger<IngredientService>.Instance);
    }

    private static Recipe ReceitaComIngredientes(params string[] nomes)
    {
        return new Recipe("Bolo", "d", 1, UserId,
            nomes.Select(nome => new RecipeIngredientRequest { Name = nome, Quantity = 1m, UnitId = 2 }), []);
    }

    private static JsonArray Ingredientes(JsonObject? receita)
    {
        return receita!["Ingredients"]!.AsArray();
    }

    private MudancaRegistrada ChangeLogRegistrado()
    {
        var call = _changeLogService.ReceivedCalls()
            .Single(call => call.GetMethodInfo().Name == nameof(IChangeLogService.RegisterChange));
        var args = call.GetArguments();

        return new MudancaRegistrada(
            call.GetMethodInfo().GetGenericArguments().Single(),
            ((IChangeLogEntity)args[0]!).Uuid,
            (ChangeLogChanges)args[1]!,
            (string)args[2]!,
            (JsonObject?)args[3],
            (JsonObject?)args[4]);
    }

    private Task NaoRegistrouChangeLog()
    {
        return _changeLogService.DidNotReceiveWithAnyArgs()
            .RegisterChange<Recipe>(default!, default, default!, default, default);
    }

    private sealed record MudancaRegistrada(
        Type EntityClass,
        Guid EntityUuid,
        ChangeLogChanges Change,
        string Description,
        JsonObject? OldValue,
        JsonObject? NewValue);

    [Fact]
    public async Task Create_RegistraAlteracaoDaReceitaComEstadoAntesEDepois()
    {
        var depois = ReceitaComIngredientes("Leite");
        _recipeRepository.CanAccessRecipe(RecipeId, UserId).Returns(true);
        _recipeRepository.GetById(RecipeId).Returns(ReceitaComIngredientes(), depois);
        _ingredientRepository.Create(Arg.Any<Ingredient>()).Returns(callInfo => callInfo.Arg<Ingredient>());

        await _service.Create(new CreateIngredientRequest
        {
            RecipeId = RecipeId, Name = "Leite", Quantity = 1m, UnitId = 2
        });

        var changeLog = ChangeLogRegistrado();
        Assert.Equal(typeof(Recipe), changeLog.EntityClass);
        Assert.Equal(depois.Uuid, changeLog.EntityUuid);
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Ingredient created", changeLog.Description);
        Assert.Empty(Ingredientes(changeLog.OldValue));
        Assert.Equal("Leite", Ingredientes(changeLog.NewValue)[0]!["Name"]!.GetValue<string>());
    }

    [Fact]
    public async Task Create_QuandoSemAcessoAReceita_NaoRegistraAlteracao()
    {
        _recipeRepository.CanAccessRecipe(RecipeId, UserId).Returns(false);

        Assert.Null(await _service.Create(new CreateIngredientRequest { RecipeId = RecipeId, Name = "Leite" }));
        await _ingredientRepository.DidNotReceiveWithAnyArgs().Create(default!);
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Update_RegistraAlteracaoDaReceitaComEstadoAntesEDepois()
    {
        var ingrediente = new Ingredient("Leite", 1m, RecipeId, 2);
        _userContext.IsAdmin().Returns(true);
        _ingredientRepository.GetById(3).Returns(ingrediente);
        _ingredientRepository.Update(Arg.Any<Ingredient>()).Returns(callInfo => callInfo.Arg<Ingredient>());
        _recipeRepository.GetById(RecipeId)
            .Returns(ReceitaComIngredientes("Leite"), ReceitaComIngredientes("Leite condensado"));

        await _service.Update(new UpdateIngredientRequest
        {
            Id = 3, Name = "Leite condensado", Quantity = 1m, UnitId = 2
        });

        var changeLog = ChangeLogRegistrado();
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Ingredient updated", changeLog.Description);
        Assert.Equal("Leite", Ingredientes(changeLog.OldValue)[0]!["Name"]!.GetValue<string>());
        Assert.Equal("Leite condensado", Ingredientes(changeLog.NewValue)[0]!["Name"]!.GetValue<string>());
    }

    [Fact]
    public async Task Update_QuandoIngredienteNaoExiste_NaoRegistraAlteracao()
    {
        _userContext.IsAdmin().Returns(true);
        _ingredientRepository.GetById(3).Returns((Ingredient?)null);

        Assert.Null(await _service.Update(new UpdateIngredientRequest { Id = 3, Name = "Leite" }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Disable_RegistraAlteracaoDaReceitaSemOIngrediente()
    {
        var ingrediente = new Ingredient("Leite", 1m, RecipeId, 2);
        _userContext.IsAdmin().Returns(true);
        _ingredientRepository.GetById(3).Returns(ingrediente);
        _recipeRepository.GetById(RecipeId).Returns(ReceitaComIngredientes("Leite"), ReceitaComIngredientes());

        Assert.True(await _service.Disable(3));

        var changeLog = ChangeLogRegistrado();
        Assert.NotNull(ingrediente.DeletedAt);
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Ingredient deleted", changeLog.Description);
        Assert.Single(Ingredientes(changeLog.OldValue));
        Assert.Empty(Ingredientes(changeLog.NewValue));
    }

    [Fact]
    public async Task Disable_QuandoNaoEncontra_RetornaFalseSemRegistrarAlteracao()
    {
        _userContext.IsAdmin().Returns(true);
        _ingredientRepository.GetById(3).Returns((Ingredient?)null);

        Assert.False(await _service.Disable(3));
        await NaoRegistrouChangeLog();
    }
}
