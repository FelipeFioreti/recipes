using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Recipes;

[Table("Categories")]
public class Category : BaseEntity, IChangeLogEntity
{
    public const EntityType Type = EntityType.CATEGORY;
    
    public Category()
    {
    }

    public Category(string name)
    {
        Name = name;
    }

    [MaxLength(255)] [Required] public string Name { get; set; } = string.Empty;
    public ICollection<Recipe>? Recipes { get; set; } = new List<Recipe>();
    
    [NotMapped] public ICollection<ChangeLog> ChangeLogs { get; } = [];

    public void Update(string name)
    {
        Name = name;
    }
}
