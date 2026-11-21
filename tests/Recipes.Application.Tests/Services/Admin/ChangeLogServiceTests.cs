using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.Services.Admin;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Admin;

namespace Recipes.Application.Tests.Services.Admin;

public class ChangeLogServiceTests
{
    private static readonly Guid EntityUuid = Guid.CreateVersion7();

    private readonly IChangeLogRepository _repository = Substitute.For<IChangeLogRepository>();
    private readonly ChangeLogService _service;

    public ChangeLogServiceTests()
    {
        _service = new ChangeLogService(_repository, NullLogger<ChangeLogService>.Instance);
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
        _repository.GetByEntity(EntityType.CATEGORY, EntityUuid)
            .Returns([new ChangeLog(EntityUuid, EntityType.CATEGORY, oldValue, newValue)]);

        var response = Assert.Single(await _service.GetByEntity(EntityType.CATEGORY, EntityUuid));

        Assert.Equal(EntityType.CATEGORY, response.EntityType);
        Assert.Equal(EntityUuid, response.EntityUuid);
        Assert.Equal("Doces", response.OldValue?["Name"]?.GetValue<string>());
        Assert.Equal("Sobremesas", response.NewValue?["Name"]?.GetValue<string>());
    }

    [Fact]
    public async Task GetByEntity_QuandoNaoHaRegistros_RetornaListaVazia()
    {
        _repository.GetByEntity(Arg.Any<EntityType>(), Arg.Any<Guid>()).Returns([]);

        Assert.Empty(await _service.GetByEntity(EntityType.RECIPE, EntityUuid));
    }
}
