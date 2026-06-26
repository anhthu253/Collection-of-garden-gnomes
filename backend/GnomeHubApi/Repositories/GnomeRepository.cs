using Microsoft.EntityFrameworkCore;
public class GnomeRepository : IGnomeRepository
{
    private readonly AppDbContext _context;

    public GnomeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Gnome>> GetAll()
    {
        return await _context.Gnomes
            .Include(g => g.GnomeGroups)
            .ThenInclude(gg => gg.Group)
            .ToListAsync();
    }

    public async Task<Gnome?> GetById(Guid id)
    {
        return await _context.Gnomes
           .Include(g => g.GnomeGroups)
           .ThenInclude(gg => gg.Group)
           .FirstOrDefaultAsync(g => g.Id == id);
    }

    public void Add(Gnome gnome)
    {
        _context.Gnomes.Add(gnome);
    }

    public void Update(Gnome gnome)
    {
        _context.Gnomes.Update(gnome);
    }

    public void Delete(Gnome gnome)
    {
        _context.Gnomes.Remove(gnome);
    }
}