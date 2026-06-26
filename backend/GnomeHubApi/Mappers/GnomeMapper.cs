public class GnomeMapper
{
    public Gnome? MapToEntity(GnomeDto gnomeDto)
    {
        if (gnomeDto == null) return null;
        return new Gnome
        {
            Name = gnomeDto.Name,
            Size = gnomeDto.Size,
            Weight = gnomeDto.Weight,
            Gender = gnomeDto.Gender,
            HatColor = gnomeDto.HatColor,
            Photo = gnomeDto.Photo,
            Price = gnomeDto.Price,
            DateOfPurchase = gnomeDto.DateOfPurchase,
            Comment = gnomeDto.Comment,
        };
    }

    public GnomeDto? MapToDto(Gnome gnome)
    {
        if (gnome == null) return null;
        return new GnomeDto
        {
            Id = gnome.Id,
            Name = gnome.Name,
            Size = gnome.Size,
            Weight = gnome.Weight,
            Gender = gnome.Gender,
            HatColor = gnome.HatColor,
            Photo = gnome.Photo,
            Price = gnome.Price,
            DateOfPurchase = gnome.DateOfPurchase,
            Comment = gnome.Comment,
            GroupIds = gnome.GnomeGroups
                .Select(gg => gg.Group.Id)
                .ToList()

        };
    }

    public List<GnomeDto?> MapToDtoList(List<Gnome> gnomes)
    {
        return gnomes.Select(MapToDto).ToList();
    }
    public void UpdateEntity(Gnome existing, GnomeDto gnomeDto)
    {
        if (existing == null || gnomeDto == null) return;

        existing.Name = gnomeDto.Name;
        existing.Size = gnomeDto.Size;
        existing.Weight = gnomeDto.Weight;
        existing.Gender = gnomeDto.Gender;
        existing.HatColor = gnomeDto.HatColor;
        existing.Photo = gnomeDto.Photo;
        existing.Price = gnomeDto.Price;
        existing.DateOfPurchase = gnomeDto.DateOfPurchase;
        existing.Comment = gnomeDto.Comment;
    }
}