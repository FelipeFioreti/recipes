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

public class StepServiceTests
{
    private const int UserId = 7;
    private const int RecipeId = 5;

    private readonly IChangeLogService _changeLogService = Substitute.For<IChangeLogService>();
    private readonly IRecipeRepository _recipeRepository = Substitute.For<IRecipeRepository>();
    private readonly StepService _service;
    private readonly IStepRepository _stepRepository = Substitute.For<IStepRepository>();
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();

    public StepServiceTests()
    {
        _userContext.GetUserId().Returns(UserId);
        _service = new StepService(_stepRepository, _recipeRepository, _changeLogService, _userContext,
            NullLogger<StepService>.Instance);
    }

    private static Recipe ReceitaComPassos(params string[] descricoes)
    {
        return new Recipe("Bolo", "d", 1, UserId, [],
            descricoes.Select((descricao, indice) => new RecipeStepRequest
            {
                Description = descricao, Position = indice + 1
            }));
    }

    private static JsonArray Passos(JsonObject? receita)
    {
        return receita!["Steps"]!.AsArray();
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
        var depois = ReceitaComPassos("Bater");
        _userContext.IsAdmin().Returns(false);
        _recipeRepository.GetByIdForUser(RecipeId, UserId).Returns(ReceitaComPassos());
        _recipeRepository.GetById(RecipeId).Returns(ReceitaComPassos(), depois);
        _stepRepository.Create(Arg.Any<Step>()).Returns(callInfo => callInfo.Arg<Step>());

        await _service.Create(new CreateStepRequest { RecipeId = RecipeId, Position = 1, Description = "Bater" });

        var changeLog = ChangeLogRegistrado();
        Assert.Equal(typeof(Recipe), changeLog.EntityClass);
        Assert.Equal(depois.Uuid, changeLog.EntityUuid);
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Step created", changeLog.Description);
        Assert.Empty(Passos(changeLog.OldValue));
        Assert.Equal("Bater", Passos(changeLog.NewValue)[0]!["Description"]!.GetValue<string>());
    }

    [Fact]
    public async Task Create_QuandoSemAcessoAReceita_NaoRegistraAlteracao()
    {
        _userContext.IsAdmin().Returns(false);
        _recipeRepository.GetByIdForUser(RecipeId, UserId).Returns((Recipe?)null);

        Assert.Null(await _service.Create(new CreateStepRequest { RecipeId = RecipeId, Description = "Bater" }));
        await _stepRepository.DidNotReceiveWithAnyArgs().Create(default!);
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Update_RegistraAlteracaoDaReceitaComEstadoAntesEDepois()
    {
        var passo = new Step(RecipeId, 1, "Bater");
        _userContext.IsAdmin().Returns(true);
        _stepRepository.GetById(3).Returns(passo);
        _stepRepository.Update(Arg.Any<Step>()).Returns(callInfo => callInfo.Arg<Step>());
        _recipeRepository.GetById(RecipeId).Returns(ReceitaComPassos("Bater"), ReceitaComPassos("Misturar"));

        await _service.Update(new UpdateStepRequest { Id = 3, Position = 1, Description = "Misturar" });

        var changeLog = ChangeLogRegistrado();
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Step updated", changeLog.Description);
        Assert.Equal("Bater", Passos(changeLog.OldValue)[0]!["Description"]!.GetValue<string>());
        Assert.Equal("Misturar", Passos(changeLog.NewValue)[0]!["Description"]!.GetValue<string>());
    }

    [Fact]
    public async Task Update_QuandoPassoNaoExiste_NaoRegistraAlteracao()
    {
        _userContext.IsAdmin().Returns(true);
        _stepRepository.GetById(3).Returns((Step?)null);

        Assert.Null(await _service.Update(new UpdateStepRequest { Id = 3, Description = "Misturar" }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Disable_RegistraAlteracaoDaReceitaSemOPasso()
    {
        var passo = new Step(RecipeId, 1, "Bater");
        _userContext.IsAdmin().Returns(true);
        _stepRepository.GetById(3).Returns(passo);
        _recipeRepository.GetById(RecipeId).Returns(ReceitaComPassos("Bater"), ReceitaComPassos());

        Assert.True(await _service.Disable(3));

        var changeLog = ChangeLogRegistrado();
        Assert.NotNull(passo.DeletedAt);
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal("Step deleted", changeLog.Description);
        Assert.Single(Passos(changeLog.OldValue));
        Assert.Empty(Passos(changeLog.NewValue));
    }

    [Fact]
    public async Task Disable_QuandoNaoEncontra_RetornaFalseSemRegistrarAlteracao()
    {
        _userContext.IsAdmin().Returns(true);
        _stepRepository.GetById(3).Returns((Step?)null);

        Assert.False(await _service.Disable(3));
        await NaoRegistrouChangeLog();
    }
}
