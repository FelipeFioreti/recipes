using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Services.Recipes;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Tests.Services.Recipes;

public class CategoryServiceTests
{
    private readonly IChangeLogService _changeLogService = Substitute.For<IChangeLogService>();
    private readonly ICategoryRepository _repository = Substitute.For<ICategoryRepository>();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _service = new CategoryService(_repository, _changeLogService, NullLogger<CategoryService>.Instance);
    }

    [Fact]
    public async Task Create_RegistraChangeLogDeCriacao()
    {
        _repository.Create(Arg.Any<Category>()).Returns(callInfo => callInfo.Arg<Category>());

        await _service.Create(new CreateCategoryRequest { Name = "Doces" });

        await _changeLogService.Received(1).RegisterChange(
            Arg.Is<Category>(category => category.Name == "Doces"),
            ChangeLogChanges.CREATE,
            "Category created",
            Arg.Is<JsonObject?>(oldValue => oldValue == null),
            Arg.Is<JsonObject?>(newValue => newValue!["Name"]!.GetValue<string>() == "Doces"));
    }

    [Fact]
    public async Task Create_QuandoRepositorioNaoPersiste_NaoRegistraChangeLog()
    {
        _repository.Create(Arg.Any<Category>()).Returns((Category?)null);

        Assert.Null(await _service.Create(new CreateCategoryRequest { Name = "Doces" }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Update_RegistraChangeLogComEstadoAntesEDepois()
    {
        var existente = new Category("Doces");
        _repository.GetById(3).Returns(existente);
        _repository.Update(Arg.Any<Category>()).Returns(callInfo => callInfo.Arg<Category>());

        await _service.Update(new UpdateCategoryRequest { Id = 3, Name = "Sobremesas" });

        await _changeLogService.Received(1).RegisterChange(
            existente,
            ChangeLogChanges.UPDATE,
            "Category updated",
            Arg.Is<JsonObject?>(oldValue => oldValue!["Name"]!.GetValue<string>() == "Doces"),
            Arg.Is<JsonObject?>(newValue => newValue!["Name"]!.GetValue<string>() == "Sobremesas"));
    }

    [Fact]
    public async Task Update_QuandoCategoriaNaoExiste_NaoRegistraChangeLog()
    {
        _repository.GetById(3).Returns((Category?)null);

        Assert.Null(await _service.Update(new UpdateCategoryRequest { Id = 3, Name = "Sobremesas" }));
        await NaoRegistrouChangeLog();
    }

    [Fact]
    public async Task Disable_RegistraChangeLogDeExclusao()
    {
        var categoria = new Category("Doces");
        _repository.GetById(3).Returns(categoria);

        Assert.True(await _service.Disable(3));
        await _changeLogService.Received(1).RegisterChange(
            categoria,
            ChangeLogChanges.DELETE,
            "Category deleted",
            Arg.Is<JsonObject?>(oldValue => oldValue!["DeletedAt"] == null),
            Arg.Is<JsonObject?>(newValue => newValue!["DeletedAt"] != null));
    }

    [Fact]
    public async Task Disable_QuandoNaoEncontra_NaoRegistraChangeLog()
    {
        _repository.GetById(3).Returns((Category?)null);

        Assert.False(await _service.Disable(3));
        await NaoRegistrouChangeLog();
    }

    private Task NaoRegistrouChangeLog()
    {
        return _changeLogService.DidNotReceiveWithAnyArgs()
            .RegisterChange<Category>(default!, default, default!, default, default);
    }
}
