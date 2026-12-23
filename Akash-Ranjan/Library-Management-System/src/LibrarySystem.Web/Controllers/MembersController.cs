using FluentValidation;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Members;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api/members")]
[Authorize(Roles = Roles.Staff)]
public sealed class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] MemberStatus? status,
        CancellationToken ct)
    {
        return Ok(await _memberService.SearchAsync(search, status, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await _memberService.GetByIdAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(
        [FromBody] CreateMemberDto dto,
        [FromServices] IValidator<CreateMemberDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        var created = await _memberService.CreateAsync(dto, null, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MemberDto>> Update(
        int id,
        [FromBody] UpdateMemberDto dto,
        [FromServices] IValidator<UpdateMemberDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        return Ok(await _memberService.UpdateAsync(id, dto, ct));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<MemberDto>> UpdateStatus(
        int id,
        [FromBody] UpdateMemberStatusDto dto,
        CancellationToken ct)
    {
        return Ok(await _memberService.UpdateStatusAsync(id, dto.Status, ct));
    }
}
