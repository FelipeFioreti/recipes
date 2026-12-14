using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Services.Recipes;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Tests.Services.Recipes;

public class RecipeServiceTests
{
    private const int UserId = 7;

    private readonly IChangeLogService _changeLogService = Substitute.For<IChangeLogService>();
    private readonly IRecipeRepository _repository = Substitute.For<IRecipeRepository>();
    private readonly RecipeService _service;
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();

    public RecipeServiceTests()
    {
        _userContext.GetUserId().Returns(UserId);
        _service = new RecipeService(_repository, _changeLogService, _userContext,
            NullLogger<RecipeService>.Instance);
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
    public async Task GetAll_QuandoAdmin_BuscaTodasAsReceitas()
    {
        _userContext.IsAdmin().Returns(true);
        _repository.GetAll(null, 1, 10).Returns(new PagedResult<Recipe>([new Recipe()], 11));

        var resultado = await _service.GetAll(null, 1, 10);

        Assert.Single(resultado.Items);
        Assert.Equal(11, resultado.Total);
        await _repository.Received(1).GetAll(null, 1, 10);
        await _repository.DidNotReceiveWithAnyArgs().GetAllForUser(default, default, default, default);
    }

    [Fact]
    public async Task GetAll_QuandoNaoAdmin_RestringeAoUsuarioAutenticado()
    {
        _userContext.IsAdmin().Returns(false);
        _repository.GetAllForUser(UserId, "bolo", 1, 10).Returns(new PagedResult<Recipe>([new Recipe()], 1));

        await _service.GetAll("bolo", 1, 10);

        await _repository.Received(1).GetAllForUser(UserId, "bolo", 1, 10);
        await _repository.DidNotReceiveWithAnyArgs().GetAll(default, default, default);
    }

    [Theory]
    [InlineData(1000, 50)]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    public async Task GetAll_LimitaOTamanhoDaPaginaEntre1E50(int sizePedido, int sizeEsperado)
    {
        _userContext.IsAdmin().Returns(true);
        _repository.GetAll(null, 0, sizeEsperado).Returns(new PagedResult<Recipe>([], 0));

        await _service.GetAll(null, 0, sizePedido);

        await _repository.Received(1).GetAll(null, 0, sizeEsperado);
    }

    [Fact]
    public async Task GetById_QuandoNaoAdmin_RestringeAoUsuarioAutenticado()
    {
        _userContext.IsAdmin().Returns(false);
        _repository.GetByIdForUser(3, UserId, false).Returns(new Recipe());

        var resultado = await _service.GetById(3);

        Assert.NotNull(resultado);
        await _repository.Received(1).GetByIdForUser(3, UserId, false);
    }

    [Fact]
    public async Task GetById_QuandoNaoEncontra_RetornaNull()
    {
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, false).Returns((Recipe?)null);

        Assert.Null(await _service.GetById(3));
    }

    [Fact]
    public async Task Create_UsaOIdDoUsuarioAutenticado()
    {
        _repository.Create(Arg.Any<Recipe>()).Returns(callInfo => callInfo.Arg<Recipe>());

        var resultado = await _service.Create(new CreateRecipeRequest
        {
            Name = "Torta",
            Description = "Descricao",
            CategoryId = 4,
            Ingredients = [new RecipeIngredientRequest { Name = "Leite", Quantity = 500m, UnitId = 3 }],
            Steps = [new RecipeStepRequest { Description = "Bater", Position = 1 }]
        });

        var criada = _repository.ReceivedCalls()
            .Single(call => call.GetMethodInfo().Name == nameof(IRecipeRepository.Create))
            .GetArguments()[0] as Recipe;

        Assert.NotNull(criada);
        Assert.Equal(UserId, criada.UserId);
        Assert.Equal("Torta", criada.Name);
        Assert.Single(criada.Ingredients);
        Assert.Single(criada.Steps);
        Assert.Equal("Torta", resultado?.Name);
    }

    [Fact]
    public async Task Update_QuandoReceitaNaoExiste_RetornaNullSemPersistir()
    {
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, true).Returns((Recipe?)null);

        Assert.Null(await _service.Update(new UpdateRecipeRequest { Id = 3, Name = "Novo" }));
        await _repository.DidNotReceiveWithAnyArgs().Update(default!);
    }

    [Fact]
    public async Task Update_CarregaComTrackingEAplicaNaMesmaInstancia()
    {
        var existente = new Recipe("Antigo", "d", 1, UserId, [], []);
        _userContext.IsAdmin().Returns(false);
        _repository.GetByIdForUser(3, UserId, true).Returns(existente);
        _repository.Update(Arg.Any<Recipe>()).Returns(callInfo => callInfo.Arg<Recipe>());

        var resultado = await _service.Update(new UpdateRecipeRequest
        {
            Id = 3, Name = "Renomeada", Description = "Nova", CategoryId = 9
        });

        Assert.Equal("Renomeada", existente.Name);
        Assert.Equal(9, existente.CategoryId);
        Assert.Equal("Renomeada", resultado?.Name);
        await _repository.Received(1).Update(existente);
    }

    [Fact]
    public async Task Disable_MarcaDeletedAtEPersiste()
    {
        var receita = new Recipe();
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, true).Returns(receita);

        Assert.True(await _service.Disable(3));
        Assert.NotNull(receita.DeletedAt);
        await _repository.Received(1).Update(receita);
    }

    [Fact]
    public async Task Disable_QuandoNaoEncontra_RetornaFalseSemPersistir()
    {
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, true).Returns((Recipe?)null);

        Assert.False(await _service.Disable(3));
        await _repository.DidNotReceiveWithAnyArgs().Update(default!);
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Create_RegistraChangeLogDeCriacao()
    {
        _repository.Create(Arg.Any<Recipe>()).Returns(callInfo => callInfo.Arg<Recipe>());

        await _service.Create(new CreateRecipeRequest
        {
            Name = "Torta", Description = "Descricao", CategoryId = 4, Ingredients = [], Steps = []
        });

        var changeLog = ChangeLogRegistrado();
        var criada = (Recipe)_repository.ReceivedCalls().Single().GetArguments()[0]!;
        Assert.Equal(ChangeLogChanges.CREATE, changeLog.Change);
        Assert.Equal(typeof(Recipe), changeLog.EntityClass);
        Assert.Equal(criada.Uuid, changeLog.EntityUuid);
        Assert.Equal("Recipe created", changeLog.Description);
        Assert.Null(changeLog.OldValue);
        Assert.Equal("Torta", changeLog.NewValue?["Name"]?.GetValue<string>());
    }

    [Fact]
    public async Task Create_QuandoRepositorioNaoPersiste_NaoRegistraChangeLog()
    {
        _repository.Create(Arg.Any<Recipe>()).Returns((Recipe?)null);

        Assert.Null(await _service.Create(new CreateRecipeRequest { Name = "Torta", Ingredients = [], Steps = [] }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Update_RegistraChangeLogComEstadoAntesEDepois()
    {
        var existente = new Recipe("Antigo", "d", 1, UserId, [], []);
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, true).Returns(existente);
        _repository.Update(Arg.Any<Recipe>()).Returns(callInfo => callInfo.Arg<Recipe>());

        await _service.Update(new UpdateRecipeRequest { Id = 3, Name = "Renomeada", Description = "d", CategoryId = 9 });

        var changeLog = ChangeLogRegistrado();
        Assert.Equal(ChangeLogChanges.UPDATE, changeLog.Change);
        Assert.Equal(existente.Uuid, changeLog.EntityUuid);
        Assert.Equal("Antigo", changeLog.OldValue?["Name"]?.GetValue<string>());
        Assert.Equal(1, changeLog.OldValue?["CategoryId"]?.GetValue<int>());
        Assert.Equal("Renomeada", changeLog.NewValue?["Name"]?.GetValue<string>());
        Assert.Equal(9, changeLog.NewValue?["CategoryId"]?.GetValue<int>());
    }

    [Fact]
    public async Task Update_QuandoReceitaNaoExiste_NaoRegistraChangeLog()
    {
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, true).Returns((Recipe?)null);

        await _service.Update(new UpdateRecipeRequest { Id = 3, Name = "Novo" });

        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Disable_RegistraChangeLogDeExclusao()
    {
        var receita = new Recipe("Bolo", "d", 1, UserId, [], []);
        _userContext.IsAdmin().Returns(true);
        _repository.GetById(3, true).Returns(receita);

        await _service.Disable(3);

        var changeLog = ChangeLogRegistrado();
        Assert.Equal(ChangeLogChanges.DELETE, changeLog.Change);
        Assert.Equal(receita.Uuid, changeLog.EntityUuid);
        Assert.Null(changeLog.OldValue?["DeletedAt"]?.GetValue<DateTime?>());
        Assert.NotNull(changeLog.NewValue?["DeletedAt"]?.GetValue<DateTime?>());
    }
}
