namespace Recipes.Domain.Common;

public record PagedResult<T>(IEnumerable<T> Items, int Total);
