public class GnomeGroupService
{
    private readonly IGnomeGroupRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly GroupService _groupService;

    public GnomeGroupService(IGnomeGroupRepository repo, IUnitOfWork unitOfWork, GroupService groupService)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _groupService = groupService;
    }

    public async Task<DateTime> AddGnomeToGroupAsync(Guid gnomeId, Guid groupId)
    {

        await _groupService.GetById(groupId);
        var gnomeGroup = new GnomeGroup
        {
            GnomeId = gnomeId,
            GroupId = groupId,
            DateAdded = DateTime.UtcNow
        };

        _repo.AddGnomeToGroup(gnomeGroup);

        await _unitOfWork.SaveAsync();
        return gnomeGroup.DateAdded;
    }
    public async Task<int> RemoveGnomeFromGroupAsync(Guid gnomeId, Guid groupId)
    {
        var existingGnomeGroup = await _repo.GetGnomeGroupByIdsAsync(gnomeId, groupId);
        if (existingGnomeGroup == null)
        {
            throw new NotFoundException($"Gnome with ID {gnomeId} is not in Group with ID {groupId}.");
        }

        _repo.RemoveGnomeFromGroup(existingGnomeGroup);

        return await _unitOfWork.SaveAsync();
    }
    public async Task<List<Group?>> GetGroupsByGnomeIdAsync(Guid gnomeId)
    {
        return await _repo.GetGroupsByGnomeIdAsync(gnomeId);
    }
    public async Task<List<Gnome?>> GetGnomesByGroupIdAsync(Guid groupId)
    {
        return await _repo.GetGnomesByGroupIdAsync(groupId);
    }
}