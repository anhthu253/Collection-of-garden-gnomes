using System.ComponentModel.DataAnnotations.Schema;

[Table("gnomes")]
public class Gnome
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; }

    [Column("size")]
    public double Size { get; set; }
    [Column("weight")]
    public double Weight { get; set; }
    [Column("gender")]
    public string Gender { get; set; }

    [Column("hat_color")]
    public string HatColor { get; set; }

    [Column("photo")]
    public string Photo { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    [Column("date_of_purchase")]
    public DateTime DateOfPurchase { get; set; }

    [Column("comment")]
    public string Comment { get; set; }

    public ICollection<GnomeGroup> GnomeGroups { get; set; }
}