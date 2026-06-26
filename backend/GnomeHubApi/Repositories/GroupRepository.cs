using Microsoft.EntityFrameworkCore;
public class GroupRepository : IGroupRepository
{
    private readonly AppDbContext _context;

    public GroupRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Group>> GetAll()
    {
        return await _context.Groups.ToListAsync();
    }

    public async Task<Group?> GetById(Guid id)
    {
        return await _context.Groups.FindAsync(id);
    }

    public void Add(Group group)
    {
        _context.Groups.Add(group);
    }

    public void Update(Group group)
    {
        _context.Groups.Update(group);

    }

    public void Delete(Group group)
    {
        _context.Groups.Remove(group);
    }

}