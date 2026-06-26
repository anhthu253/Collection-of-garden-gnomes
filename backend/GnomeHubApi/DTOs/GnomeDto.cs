public class GnomeDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; }
    public double Size { get; set; }
    public double Weight { get; set; }
    public string Gender { get; set; }
    public string HatColor { get; set; }
    public string Photo { get; set; }
    public decimal Price { get; set; }
    public DateTime DateOfPurchase { get; set; }
    public string Comment { get; set; }
    public List<Guid>? GroupIds { get; set; }
}