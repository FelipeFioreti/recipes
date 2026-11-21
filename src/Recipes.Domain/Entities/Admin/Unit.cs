using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Admin;

[Table("Units")]
public class Unit : BaseEntity, IChangeLogEntity
{
    public const EntityType Type = EntityType.UNIT;

    public Unit()
    {
    }

    public Unit(string name, bool showAbbreviation, string abbreviation)
    {
        Name = name;
        ShowAbbreviation = showAbbreviation;
        Abbreviation = abbreviation;
    }


    [MaxLength(50)] [Required] public string Name { get; set; } = string.Empty;
    [Required] public bool ShowAbbreviation { get; set; }

    [MaxLength(10)] public string Abbreviation { get; set; } = string.Empty;

    [NotMapped] public ICollection<ChangeLog> ChangeLogs { get; } = [];

    public void Update(string name, bool showAbbreviation, string abbreviation)
    {
        Name = name;
        ShowAbbreviation = showAbbreviation;
        Abbreviation = abbreviation;
    }
}
