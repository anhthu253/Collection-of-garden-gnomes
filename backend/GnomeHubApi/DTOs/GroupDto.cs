using System.ComponentModel.DataAnnotations;
public class GroupDto
{
    public Guid? Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    public string Comment { get; set; }
}