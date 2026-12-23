using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Dashboard;
using LibrarySystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = Roles.Staff)]
public sealed class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(CancellationToken ct)
    {
        return Ok(await _dashboardService.GetSummaryAsync(ct));
    }
}
