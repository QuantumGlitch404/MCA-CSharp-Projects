using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Fines;
using LibrarySystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api/fines")]
[Authorize(Roles = Roles.Staff)]
public sealed class FinesController : ControllerBase
{
    private readonly IFineService _fineService;

    public FinesController(IFineService fineService)
    {
        _fineService = fineService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FineDto>>> GetAll(
        [FromQuery] bool? isPaid,
        CancellationToken ct)
    {
        return Ok(await _fineService.GetAllAsync(isPaid, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FineDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await _fineService.GetByIdAsync(id, ct));
    }

    [HttpPut("{id:int}/pay")]
    public async Task<ActionResult<FineDto>> Pay(int id, CancellationToken ct)
    {
        return Ok(await _fineService.PayAsync(id, ct));
    }
}
