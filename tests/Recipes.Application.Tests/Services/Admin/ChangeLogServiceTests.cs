using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Services.Admin;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Entities.Users;
using Recipes.Domain.Interfaces.Admin;

namespace Recipes.Application.Tests.Services.Admin;

public class ChangeLogServiceTests
{
    private static readonly Guid EntityUuid = Guid.CreateVersion7();

    private readonly IChangeLogRepository _repository = Substitute.For<IChangeLogRepository>();
    private readonly ChangeLogService _service;
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();

    public ChangeLogServiceTests()
    {
        _service = new ChangeLogService(_repository, _userContext, NullLogger<ChangeLogService>.Instance);
    }

    [Fact]
    public async Task GetByEntity_RepassaTipoEUuidParaORepositorio()
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>()).Returns([]);

        await _service.GetByEntity(Category.Type, EntityUuid);

        await _repository.Received(1).GetByEntity(EntityType.CATEGORY, EntityUuid);
    }

    [Fact]
    public async Task GetByEntity_MapeiaOsRegistrosParaResponse()
    {
        var oldValue = new JsonObject { ["Name"] = "Doces" };
        var newValue = new JsonObject { ["Name"] = "Sobremesas" };
        var user = new User("Felipe", "felipe@exemplo.com", "hash");
        _repository.GetByEntity(EntityType.CATEGORY, EntityUuid)
            .Returns([
                new ChangeLog(EntityUuid, EntityType.CATEGORY, ChangeLogChanges.UPDATE, "Category updated",
                    oldValue, newValue, 7) { User = user }
            ]);

        var response = Assert.Single(await _service.GetByEntity(EntityType.CATEGORY, EntityUuid));

        Assert.Equal(EntityType.CATEGORY, response.EntityType);
        Assert.Equal(EntityUuid, response.EntityUuid);
        Assert.Equal(ChangeLogChanges.UPDATE, response.Change);
        Assert.Equal("Category updated", response.Description);
        Assert.Equal("Doces", response.OldValue?["Name"]?.GetValue<string>());
        Assert.Equal("Sobremesas", response.NewValue?["Name"]?.GetValue<string>());
        Assert.Equal(7, response.UserId);
        Assert.Equal("Felipe", response.User?.Name);
        Assert.False(JsonSerializer.SerializeToNode(response.User)!.AsObject().ContainsKey("Email"));
    }

    [Fact]
    public async Task GetByEntity_QuandoAlteracaoFoiSemLogin_RetornaUserNulo()
    {
        _repository.GetByEntity(EntityType.USER, EntityUuid)
            .Returns([
                new ChangeLog(EntityUuid, EntityType.USER, ChangeLogChanges.CREATE, "User created",
                    null, new JsonObject { ["Name"] = "Felipe" }, null)
            ]);

        var response = Assert.Single(await _service.GetByEntity(EntityType.USER, EntityUuid));

        Assert.Null(response.UserId);
        Assert.Null(response.User);
    }

    [Fact]
    public async Task GetByEntity_QuandoNaoHaRegistros_RetornaListaVazia()
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>()).Returns([]);

        Assert.Empty(await _service.GetByEntity(EntityType.RECIPE, EntityUuid));
    }

    [Fact]
    public async Task RegisterChange_MontaOChangeLogEPersiste()
    {
        var recipe = new Recipe("Bolo", "d", 1, 7, [], []);
        var oldValue = new JsonObject { ["Name"] = "Antigo" };
        var newValue = new JsonObject { ["Name"] = "Bolo" };
        _userContext.GetUserIdOrNull().Returns(7);

        await _service.RegisterChange(recipe, ChangeLogChanges.UPDATE, "Recipe updated",
            oldValue, newValue);

        await _repository.Received(1).Create(Arg.Is<ChangeLog>(changeLog =>
            changeLog.EntityType == EntityType.RECIPE &&
            changeLog.EntityUuid == recipe.Uuid &&
            changeLog.Change == ChangeLogChanges.UPDATE &&
            changeLog.Description == "Recipe updated" &&
            changeLog.OldValue == oldValue &&
            changeLog.NewValue == newValue &&
            changeLog.UserId == 7));
    }

    [Fact]
    public async Task RegisterChange_SemUsuarioAutenticado_GravaUserIdNulo()
    {
        var category = new Category("Doces");
        _userContext.GetUserIdOrNull().Returns((int?)null);

        await _service.RegisterChange(category, ChangeLogChanges.CREATE, "Category created",
            null, new JsonObject { ["Name"] = "Doces" });

        await _repository.Received(1).Create(Arg.Is<ChangeLog>(changeLog => changeLog.UserId == null));
    }
}
