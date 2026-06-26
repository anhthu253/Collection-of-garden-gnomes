using System.ComponentModel.DataAnnotations.Schema;

[Table("groups")]
public class Group
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; }

    [Column("comment")]
    public string Comment { get; set; }

    public ICollection<GnomeGroup> GnomeGroups { get; set; }
}