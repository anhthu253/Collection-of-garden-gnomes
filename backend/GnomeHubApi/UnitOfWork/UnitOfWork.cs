public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IGnomeRepository Gnomes { get; }
    public IGroupRepository Groups { get; }
    public IGnomeGroupRepository GnomeGroups { get; }

    public UnitOfWork(AppDbContext context,
                      IGnomeRepository gnomeRepo,
                      IGroupRepository groupRepo,
                      IGnomeGroupRepository gnomeGroupRepo)
    {
        _context = context;
        Gnomes = gnomeRepo;
        Groups = groupRepo;
        GnomeGroups = gnomeGroupRepo;
    }

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }
}