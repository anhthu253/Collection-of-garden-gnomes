using Microsoft.EntityFrameworkCore;
public class GnomeGroupRepository : IGnomeGroupRepository
{
    private readonly AppDbContext _context;

    public GnomeGroupRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddGnomeToGroup(GnomeGroup gnomeGroup)
    {
        _context.GnomeGroups.Add(gnomeGroup);

    }
    public void RemoveGnomeFromGroup(GnomeGroup gnomeGroup)
    {
        _context.GnomeGroups.Remove(gnomeGroup);
    }

    public async Task<List<Group?>> GetGroupsByGnomeIdAsync(Guid gnomeId)
    {
        return await _context.GnomeGroups
            .Where(gg => gg.GnomeId == gnomeId)
            .Select(gg => gg.Group)
            .ToListAsync();
    }

    public async Task<List<Gnome?>> GetGnomesByGroupIdAsync(Guid groupId)
    {
        return await _context.GnomeGroups
            .Where(gg => gg.GroupId == groupId)
            .Select(gg => gg.Gnome)
            .ToListAsync();
    }
    public async Task<GnomeGroup?> GetGnomeGroupByIdsAsync(Guid gnomeId, Guid groupId)
    {
        return await _context.GnomeGroups
            .FirstOrDefaultAsync(gg =>
                gg.GnomeId == gnomeId &&
                gg.GroupId == groupId);
    }

}