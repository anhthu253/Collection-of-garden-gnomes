public class GroupService
{
    private readonly IGroupRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly GroupMapper _groupMapper;
    public GroupService(IGroupRepository repo, IUnitOfWork unitOfWork, GroupMapper groupMapper)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _groupMapper = groupMapper;
    }

    public Task<List<Group>> GetAll() => _repo.GetAll();
    public async Task<Group> GetById(Guid id)
    {
        var group = await _repo.GetById(id);
        if (group == null)
        {
            throw new NotFoundException($"Group with ID {id} not found.");
        }
        return group;
    }
    public async Task<Guid> Add(GroupDto groupDto)
    {
        var group = _groupMapper.MapToEntity(groupDto);
        if (group == null)
            throw new ArgumentException("Group cannot be null");
        _repo.Add(group);
        await _unitOfWork.SaveAsync();
        var id = group.Id; // ID is generated after saving
        return id;
    }

    public async Task<int> Update(Guid id, GroupDto groupDto)
    {
        if (groupDto == null)
            throw new ArgumentException("Group cannot be null");
        var existing = await _repo.GetById(id);
        if (existing == null)
            throw new NotFoundException($"Group with ID {id} not found.");
        _groupMapper.UpdateEntity(existing, groupDto);
        _repo.Update(existing);
        return await _unitOfWork.SaveAsync();
    }
    public async Task<int> Delete(Guid id)
    {
        var existing = await _repo.GetById(id);
        if (existing == null)
            throw new NotFoundException($"Group with ID {id} not found.");
        _repo.Delete(existing);
        return await _unitOfWork.SaveAsync();
    }
}