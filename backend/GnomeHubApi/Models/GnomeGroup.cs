using System.ComponentModel.DataAnnotations.Schema;

[Table("gnome_groups")]
public class GnomeGroup
{
    [Column("gnome_id")]
    public Guid GnomeId { get; set; }
    public Gnome? Gnome { get; set; }

    [Column("group_id")]
    public Guid GroupId { get; set; }
    public Group? Group { get; set; }

    [Column("date_added")]
    public DateTime DateAdded { get; set; }
}