public class GroupMapper
{
    public Group? MapToEntity(GroupDto groupDto)
    {
        if (groupDto == null) return null;
        return new Group
        {
            Name = groupDto.Name,
            Comment = groupDto.Comment
        };
    }

    public GroupDto? MapToDto(Group group)
    {
        if (group == null) return null;

        return new GroupDto
        {
            Name = group.Name,
            Comment = group.Comment
        };
    }
    public void UpdateEntity(Group existing, GroupDto groupDto)
    {
        if (existing == null || groupDto == null) return;
        existing.Name = groupDto.Name;
        existing.Comment = groupDto.Comment;
    }
}
