public interface IUnitOfWork
{
    IGnomeRepository Gnomes { get; }
    IGroupRepository Groups { get; }
    IGnomeGroupRepository GnomeGroups { get; }

    Task<int> SaveAsync();
}