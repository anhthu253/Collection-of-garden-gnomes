public interface IGroupRepository
{
    Task<List<Group>> GetAll();
    Task<Group?> GetById(Guid id);
    void Add(Group group);
    void Update(Group group);
    void Delete(Group group);
}