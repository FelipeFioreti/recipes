using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Services.Recipes;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Tests.Services.Recipes;

public class UnitServiceTests
{
    private readonly IChangeLogService _changeLogService = Substitute.For<IChangeLogService>();
    private readonly IUnitRepository _repository = Substitute.For<IUnitRepository>();
    private readonly UnitService _service;

    public UnitServiceTests()
    {
        _service = new UnitService(_repository, _changeLogService, NullLogger<UnitService>.Instance);
    }

    [Fact]
    public async Task Create_RegistraChangeLogDeCriacao()
    {
        _repository.Create(Arg.Any<Unit>()).Returns(callInfo => callInfo.Arg<Unit>());

        await _service.Create(new CreateUnitRequest { Name = "Grama", ShowAbbreviation = true, Abbreviation = "g" });

        await _changeLogService.Received(1).RegisterChange(
            Arg.Is<Unit>(unit => unit.Name == "Grama"),
            ChangeLogChanges.CREATE,
            "Unit created",
            Arg.Is<JsonObject?>(oldValue => oldValue == null),
            Arg.Is<JsonObject?>(newValue => newValue!["Abbreviation"]!.GetValue<string>() == "g"));
    }

    [Fact]
    public async Task Create_QuandoRepositorioNaoPersiste_NaoRegistraChangeLog()
    {
        _repository.Create(Arg.Any<Unit>()).Returns((Unit?)null);

        Assert.Null(await _service.Create(new CreateUnitRequest { Name = "Grama" }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Update_RegistraChangeLogComEstadoAntesEDepois()
    {
        var existente = new Unit("Grama", true, "g");
        _repository.GetById(3).Returns(existente);
        _repository.Update(Arg.Any<Unit>()).Returns(callInfo => callInfo.Arg<Unit>());

        await _service.Update(new UpdateUnitRequest
        {
            Id = 3, Name = "Quilograma", ShowAbbreviation = false, Abbreviation = "kg"
        });

        await _changeLogService.Received(1).RegisterChange(
            existente,
            ChangeLogChanges.UPDATE,
            "Unit updated",
            Arg.Is<JsonObject?>(oldValue =>
                oldValue!["Name"]!.GetValue<string>() == "Grama" &&
                oldValue["ShowAbbreviation"]!.GetValue<bool>()),
            Arg.Is<JsonObject?>(newValue =>
                newValue!["Name"]!.GetValue<string>() == "Quilograma" &&
                !newValue["ShowAbbreviation"]!.GetValue<bool>()));
    }

    [Fact]
    public async Task Update_QuandoUnidadeNaoExiste_NaoRegistraChangeLog()
    {
        _repository.GetById(3).Returns((Unit?)null);

        Assert.Null(await _service.Update(new UpdateUnitRequest { Id = 3, Name = "Quilograma" }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Disable_RegistraChangeLogDeExclusao()
    {
        var unidade = new Unit("Grama", true, "g");
        _repository.GetById(3).Returns(unidade);

        Assert.True(await _service.Disable(3));
        await _changeLogService.Received(1).RegisterChange(
            unidade,
            ChangeLogChanges.DELETE,
            "Unit deleted",
            Arg.Is<JsonObject?>(oldValue => oldValue!["DeletedAt"] == null),
            Arg.Is<JsonObject?>(newValue => newValue!["DeletedAt"] != null));
    }

    [Fact]
    public async Task Disable_QuandoNaoEncontra_NaoRegistraChangeLog()
    {
        _repository.GetById(3).Returns((Unit?)null);

        Assert.False(await _service.Disable(3));
        await NaoRegistrouChangeLog();
    }

    private Task NaoRegistrouChangeLog()
    {
        return _changeLogService.DidNotReceiveWithAnyArgs()
            .RegisterChange<Unit>(default!, default, default!, default, default);
    }
}
