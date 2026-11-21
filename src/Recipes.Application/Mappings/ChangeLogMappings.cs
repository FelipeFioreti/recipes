using Recipes.Application.DTOs.Admin;
using Recipes.Domain.Entities.Admin;

namespace Recipes.Application.Mappings;

public static class ChangeLogMappings
{
    public static ChangeLogResponse ToResponse(this ChangeLog changeLog)
    {
        return new ChangeLogResponse(changeLog);
    }
}
