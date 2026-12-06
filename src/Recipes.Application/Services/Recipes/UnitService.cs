using Recipes.Application.Constants;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Recipes;
using Recipes.Application.Mappings;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Services.Recipes;

public class UnitService(IUnitRepository unitRepository, ILogger<UnitService> logger) : IUnitService
{
    public async Task<PagedResult<UnitResponse>> GetAll(string? name, int page, int size)
    {
        logger.LogDebug("GetAll()");

        page = Math.Max(page, 0);
        size = Math.Clamp(size, 1, Pagination.MaxPageSize);

        var result = await unitRepository.GetAll(name, page, size);

        return new PagedResult<UnitResponse>(result.Items.Select(unit => unit.ToResponse()), result.Total);
    }

    public async Task<UnitResponse?> GetById(int id)
    {
        logger.LogDebug("GetById()");

        var unit = await unitRepository.GetById(id);

        return unit?.ToResponse();
    }

    public async Task<UnitResponse?> Create(CreateUnitRequest request)
    {
        logger.LogDebug("Create()");

        var unit = await unitRepository.Create(new Unit(request.Name, request.ShowAbbreviation, request.Abbreviation));

        return unit?.ToResponse();
    }

    public async Task<UnitResponse?> Update(UpdateUnitRequest request)
    {
        logger.LogDebug("Update()");

        if(await unitRepository.GetById(request.Id) is not {} existingUnit)
            return null;

        existingUnit.Update(request.Name, request.ShowAbbreviation, request.Abbreviation);

        var updatedUnit = await unitRepository.Update(existingUnit);

        return updatedUnit?.ToResponse();
    }

    public async Task<bool> Disable(int id)
    {
        logger.LogDebug("Disable()");

        var unit = await unitRepository.GetById(id);

        if (unit == null)
            return false;

        unit.Disable();
        await unitRepository.Update(unit);

        return true;
    }
}
