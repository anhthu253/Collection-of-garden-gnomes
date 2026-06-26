public interface IGnomeGroupRepository
{
    void AddGnomeToGroup(GnomeGroup gnomeGroup);
    void RemoveGnomeFromGroup(GnomeGroup gnomeGroup);

    Task<List<Group?>> GetGroupsByGnomeIdAsync(Guid gnomeId);
    Task<List<Gnome?>> GetGnomesByGroupIdAsync(Guid groupId);
    Task<GnomeGroup?> GetGnomeGroupByIdsAsync(Guid gnomeId, Guid groupId);
}