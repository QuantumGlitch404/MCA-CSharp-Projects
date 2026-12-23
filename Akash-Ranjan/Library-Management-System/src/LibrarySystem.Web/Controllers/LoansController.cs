using System.Security.Claims;
using FluentValidation;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api/loans")]
[Authorize]
public sealed class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;
    private readonly IMemberService _memberService;

    public LoansController(ILoanService loanService, IMemberService memberService)
    {
        _loanService = loanService;
        _memberService = memberService;
    }

    [HttpGet]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<IReadOnlyList<LoanDto>>> GetAll(
        [FromQuery] LoanStatus? status,
        CancellationToken ct)
    {
        return Ok(await _loanService.GetAllAsync(status, ct));
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<LoanDto>>> GetMyLoans(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var member = await _memberService.GetByUserIdAsync(userId, ct);
        if (member is null)
        {
            return Ok(Array.Empty<LoanDto>());
        }

        return Ok(await _loanService.GetByMemberIdAsync(member.Id, ct));
    }

    [HttpGet("overdue")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<IReadOnlyList<LoanDto>>> GetOverdue(CancellationToken ct)
    {
        return Ok(await _loanService.GetOverdueAsync(ct));
    }

    [HttpPost("borrow")]
    public async Task<ActionResult<LoanDto>> Borrow(
        [FromBody] BorrowBookDto dto,
        [FromServices] IValidator<BorrowBookDto> validator,
        CancellationToken ct)
    {
        var isStaff = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Librarian);
        if (!isStaff)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = userId is null ? null : await _memberService.GetByUserIdAsync(userId, ct);
            if (member is null || member.Id != dto.MemberId)
            {
                return Forbid();
            }
        }

        await validator.ValidateAndThrowAsync(dto, ct);
        var loan = await _loanService.BorrowAsync(dto, ct);
        return Created($"/api/loans/{loan.Id}", loan);
    }

    [HttpPost("{id:int}/return")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<LoanDto>> Return(int id, CancellationToken ct)
    {
        var loan = await _loanService.ReturnAsync(id, DateTime.UtcNow, ct);
        return Ok(loan);
    }
}
