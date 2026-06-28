public class GnomeService
{
    private readonly IGnomeRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly GnomeMapper _gnomeMapper;
    private readonly GnomeGroupService _gnomeGroupService;
    public GnomeService(IGnomeRepository repo, IUnitOfWork unitOfWork, GnomeMapper gnomeMapper, GnomeGroupService gnomeGroupService)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _gnomeMapper = gnomeMapper;
        _gnomeGroupService = gnomeGroupService;
    }

    public async Task<List<GnomeDto?>> GetAll()
    {
        var gnomes = await _repo.GetAll();
        var gnomeDtos = _gnomeMapper.MapToDtoList(gnomes);
        return gnomeDtos;
    }

    public async Task<GnomeDto?> GetById(Guid id)
    {
        var gnome = await _repo.GetById(id);
        if (gnome == null)
        {
            throw new NotFoundException($"Gnome with ID {id} not found.");
        }
        var gnomeDto = _gnomeMapper.MapToDto(gnome);
        return gnomeDto;
    }

    public async Task<GnomeDto?> Add(GnomeDto gnomeDto)
    {
        var gnome = _gnomeMapper.MapToEntity(gnomeDto);
        if (gnome == null)
            throw new ArgumentException("Gnome cannot be null");
        _repo.Add(gnome);
        await _unitOfWork.SaveAsync();

        if (gnomeDto.GroupIds != null && gnomeDto.GroupIds.Count > 0)
        {
            foreach (var groupId in gnomeDto.GroupIds)
            {
                await _gnomeGroupService.AddGnomeToGroupAsync(gnome.Id, groupId);
            }
        }
        await _unitOfWork.SaveAsync();
        var res = _gnomeMapper.MapToDto(gnome);
        return res;
    }
    public async Task<GnomeDto?> Update(Guid id, GnomeDto gnomeDto)
    {
        if (gnomeDto == null)
            throw new ArgumentException("Gnome cannot be null");
        var existing = await _repo.GetById(id);
        if (existing == null)
            throw new NotFoundException($"Gnome with ID {id} not found.");
        _gnomeMapper.UpdateEntity(existing, gnomeDto);
        _repo.Update(existing);
        await _unitOfWork.SaveAsync();
        if (gnomeDto.GroupIds != null && gnomeDto.GroupIds.Count > 0)
        {
            var currentGroups = await _gnomeGroupService.GetGroupsByGnomeIdAsync(id);

            // remove old
            foreach (var group in currentGroups)
            {
                await _gnomeGroupService.RemoveGnomeFromGroupAsync(id, group.Id);
            }

            // add new
            foreach (var groupId in gnomeDto.GroupIds)
            {
                await _gnomeGroupService.AddGnomeToGroupAsync(id, groupId);
            }
        }
        var res = _gnomeMapper.MapToDto(existing);
        return res;
    }
    public async Task Delete(Guid id)
    {
        var existing = await _repo.GetById(id);
        if (existing == null)
            throw new NotFoundException($"Gnome with ID {id} not found.");
        _repo.Delete(existing);
        await _unitOfWork.SaveAsync();
    }
}
