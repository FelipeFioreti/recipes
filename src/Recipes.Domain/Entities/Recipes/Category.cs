using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Recipes;

public class Category : BaseEntity, IChangeLogEntity
{
    public static EntityType Type => EntityType.CATEGORY;
    
    public Category()
    {
    }

    public Category(string name)
    {
        Name = name;
    }

    public string Name { get; set; } = string.Empty;
    [JsonIgnore] public ICollection<Recipe>? Recipes { get; set; } = new List<Recipe>();
    
    [JsonIgnore] [NotMapped] public ICollection<ChangeLog> ChangeLogs { get; } = [];

    public void Update(string name)
    {
        Name = name;
    }
}
