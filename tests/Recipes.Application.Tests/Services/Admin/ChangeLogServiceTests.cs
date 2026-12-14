using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Services.Admin;
using Recipes.Domain.Common;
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
    public async Task GetByEntity_RepassaTipoUuidEPaginaParaORepositorio()
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns(new PagedResult<ChangeLog>([], 0));

        await _service.GetByEntity(Category.Type, EntityUuid, 2, 10);

        await _repository.Received(1).GetByEntity(EntityType.CATEGORY, EntityUuid, 2, 10);
    }

    [Fact]
    public async Task GetByEntity_RetornaOTotalDoRepositorio()
    {
        _repository.GetByEntity(EntityType.RECIPE, EntityUuid, 0, 10)
            .Returns(new PagedResult<ChangeLog>([
                new ChangeLog(EntityUuid, EntityType.RECIPE, ChangeLogChanges.UPDATE, "Recipe updated",
                    null, null, 7)
            ], 23));

        var resultado = await _service.GetByEntity(EntityType.RECIPE, EntityUuid, 0, 10);

        Assert.Single(resultado.Items);
        Assert.Equal(23, resultado.Total);
    }

    [Theory]
    [InlineData(1000, 50)]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    public async Task GetByEntity_LimitaOTamanhoDaPaginaEntre1E50(int sizePedido, int sizeEsperado)
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns(new PagedResult<ChangeLog>([], 0));

        await _service.GetByEntity(EntityType.RECIPE, EntityUuid, 0, sizePedido);

        await _repository.Received(1).GetByEntity(EntityType.RECIPE, EntityUuid, 0, sizeEsperado);
    }

    [Fact]
    public async Task GetByEntity_QuandoPaginaNegativa_BuscaAPrimeiraPagina()
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns(new PagedResult<ChangeLog>([], 0));

        await _service.GetByEntity(EntityType.RECIPE, EntityUuid, -3, 10);

        await _repository.Received(1).GetByEntity(EntityType.RECIPE, EntityUuid, 0, 10);
    }

    [Fact]
    public async Task GetByEntity_MapeiaOsRegistrosParaResponse()
    {
        var oldValue = new JsonObject { ["Name"] = "Doces" };
        var newValue = new JsonObject { ["Name"] = "Sobremesas" };
        var user = new User("Felipe", "felipe@exemplo.com", "hash");
        _repository.GetByEntity(EntityType.CATEGORY, EntityUuid, 0, 10)
            .Returns(new PagedResult<ChangeLog>([
                new ChangeLog(EntityUuid, EntityType.CATEGORY, ChangeLogChanges.UPDATE, "Category updated",
                    oldValue, newValue, 7) { User = user }
            ], 1));

        var response = Assert.Single((await _service.GetByEntity(EntityType.CATEGORY, EntityUuid, 0, 10)).Items);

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
        _repository.GetByEntity(EntityType.USER, EntityUuid, 0, 10)
            .Returns(new PagedResult<ChangeLog>([
                new ChangeLog(EntityUuid, EntityType.USER, ChangeLogChanges.CREATE, "User created",
                    null, new JsonObject { ["Name"] = "Felipe" }, null)
            ], 1));

        var response = Assert.Single((await _service.GetByEntity(EntityType.USER, EntityUuid, 0, 10)).Items);

        Assert.Null(response.UserId);
        Assert.Null(response.User);
    }

    [Fact]
    public async Task GetByEntity_QuandoNaoHaRegistros_RetornaListaVazia()
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<int>())
            .Returns(new PagedResult<ChangeLog>([], 0));

        var resultado = await _service.GetByEntity(EntityType.RECIPE, EntityUuid, 0, 10);

        Assert.Empty(resultado.Items);
        Assert.Equal(0, resultado.Total);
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
