using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Admin;

public class Unit : BaseEntity, IChangeLogEntity
{
    public static EntityType Type => EntityType.UNIT;

    public Unit()
    {
    }

    public Unit(string name, bool showAbbreviation, string abbreviation)
    {
        Name = name;
        ShowAbbreviation = showAbbreviation;
        Abbreviation = abbreviation;
    }


    public string Name { get; set; } = string.Empty;
    public bool ShowAbbreviation { get; set; }

    public string Abbreviation { get; set; } = string.Empty;

    [JsonIgnore] [NotMapped] public ICollection<ChangeLog> ChangeLogs { get; } = [];

    public void Update(string name, bool showAbbreviation, string abbreviation)
    {
        Name = name;
        ShowAbbreviation = showAbbreviation;
        Abbreviation = abbreviation;
    }
}
