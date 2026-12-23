using FluentValidation;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Auth;
using LibrarySystem.Application.DTOs.Members;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IMemberService _memberService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService jwtTokenService,
        IMemberService memberService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _memberService = memberService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login(
        [FromBody] LoginRequestDto request,
        [FromServices] IValidator<LoginRequestDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var check = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!check.Succeeded)
        {
            return Unauthorized(new { message = check.IsLockedOut ? "Account is locked." : "Invalid email or password." });
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var response = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email ?? request.Email,
            user.FullName,
            user.MemberId,
            roles);

        return Ok(response);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Register(
        [FromBody] RegisterRequestDto request,
        [FromServices] IValidator<RegisterRequestDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return Conflict(new { message = "An account with this email already exists." });
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = request.FullName.Trim(),
            IsAdmin = false
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        await _userManager.AddToRoleAsync(user, Roles.Member);

        var parts = request.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var member = await _memberService.CreateAsync(new CreateMemberDto
        {
            FirstName = parts.Length > 0 ? parts[0] : "Library",
            LastName = parts.Length > 1 ? parts[1] : "Member",
            Email = email,
            Phone = request.Phone,
            Address = request.Address
        }, user.Id, ct);

        user.MemberId = member.Id;
        await _userManager.UpdateAsync(user);

        var response = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email,
            user.FullName,
            user.MemberId,
            new[] { Roles.Member });

        return CreatedAtAction(nameof(Login), response);
    }
}
