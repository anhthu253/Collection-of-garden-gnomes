using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api")]
public class MainController : ControllerBase
{
    private readonly GnomeService _gnomeService;
    private readonly GroupService _groupService;
    private readonly GnomeGroupService _gnomeGroupService;
    private readonly IValidator<GnomeDto> _validator;

    public MainController(GnomeService gnomeService, GroupService groupService, GnomeGroupService gnomeGroupService, IValidator<GnomeDto> validator)
    {
        _gnomeService = gnomeService;
        _groupService = groupService;
        _gnomeGroupService = gnomeGroupService;
        _validator = validator;

    }

    [HttpGet("gnomes")]
    public async Task<ActionResult<Gnome>> GetGnomes()
    {
        var gnomes = await _gnomeService.GetAll();
        return Ok(gnomes);
    }

    [HttpGet("gnomes/{id}")]
    public async Task<ActionResult<Gnome>> GetGnome(Guid id)
    {
        var gnome = await _gnomeService.GetById(id);
        return Ok(gnome);
    }

    [HttpPost("gnomes")]
    public async Task<IActionResult> CreateGnome(GnomeDto gnomeDto)
    {
        var validation = await _validator.ValidateAsync(gnomeDto);
        if (!validation.IsValid)
            return BadRequest(new
            {
                message = "Validation failed",
                errors = validation.Errors.Select(x => x.ErrorMessage)
            });

        var created = await _gnomeService.Add(gnomeDto);
        return CreatedAtAction(
            nameof(GetGnome),
            new { id = created?.Id },
            created
        );
    }

    [HttpPut("gnomes/{id}")]
    public async Task<ActionResult<Gnome>> UpdateGnome(Guid id, [FromBody] GnomeDto gnomeDto)
    {
        var validation = await _validator.ValidateAsync(gnomeDto);
        if (!validation.IsValid)
            return BadRequest(new
            {
                message = "Validation failed",
                errors = validation.Errors.Select(x => x.ErrorMessage)
            });

        var result = await _gnomeService.Update(id, gnomeDto);
        return Ok(result);
    }

    [HttpDelete("gnomes/{id}")]
    public async Task<ActionResult<Gnome>> DeleteGnome(Guid id)
    {
        await _gnomeService.Delete(id);
        return Ok(id);
    }

    [HttpGet("groups")]
    public async Task<ActionResult<Group>> GetGroups()
    {
        var groups = await _groupService.GetAll();
        return Ok(groups);
    }

    [HttpGet("groups/{id}")]
    public async Task<ActionResult<Group>> GetGroup(Guid id)
    {
        var group = await _groupService.GetById(id);
        return Ok(group);
    }

    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup(GroupDto groupDto)
    {
        var id = await _groupService.Add(groupDto);
        return CreatedAtAction(
            nameof(GetGroup),
            new { id = id },
            null
        );
    }

    [HttpPut("groups/{id}")]
    public async Task<ActionResult<Group>> UpdateGroup(Guid id, GroupDto groupDto)
    {
        await _groupService.Update(id, groupDto);
        return NoContent();
    }

    [HttpDelete("groups/{id}")]
    public async Task<ActionResult<Group>> DeleteGroup(Guid id)
    {
        await _groupService.Delete(id);
        return NoContent();
    }

    [HttpPost("group/{groupId}/gnomes/{gnomeId}")]
    public async Task<IActionResult> AddGnomeToGroup(Guid groupId, Guid gnomeId)
    {
        var dateAdded = await _gnomeGroupService.AddGnomeToGroupAsync(gnomeId, groupId);

        return Ok(new
        {
            message = "Gnome successfully added to group at " + dateAdded.ToString("u")
        });
    }

    [HttpDelete("group/{groupId}/gnomes/{gnomeId}")]
    public async Task<IActionResult> RemoveGnomeFromGroup(Guid groupId, Guid gnomeId)
    {
        await _gnomeGroupService.RemoveGnomeFromGroupAsync(gnomeId, groupId);
        return Ok(new
        {
            message = "Gnome successfully removed from group"
        });
    }
}


