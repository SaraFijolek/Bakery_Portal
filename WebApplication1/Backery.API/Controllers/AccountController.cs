using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Security.Claims;
using WebApplication2.Backery.API.DTO;
using WebApplication2.Backery.Services.Services.Interfaces;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Models;
using WebApplication2.Properties.Services.Interfaces;

namespace WebApplication2.Backery.API.Controllers;


[AllowAnonymous]
[ApiController]
[Route("account")]
public class AccountController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IJwtTokenService _tokenService;
    private readonly IAdminsSessionsService _adminsSessionsService;

    public AccountController(IJwtTokenService tokenService,
        UserManager<User> userManager, SignInManager<User> signInManager,
        IAdminsSessionsService adminsSessionsService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _adminsSessionsService = adminsSessionsService;
    }

    private async Task RecordAdminSessionAsync(User user, IList<string> roles, string jti, DateTime expiresAt)
    {
        if (!roles.Contains("Admin"))
            return;

        await _adminsSessionsService.CreateAdminSessionAsync(new CreateAdminSessionDto
        {
            AdminId = user.Id,
            SessionToken = jti,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            UserAgent = Request.Headers.UserAgent.ToString() is { Length: > 0 } ua ? ua : "unknown",
            ExpiresAt = expiresAt,
            IsActive = true
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult> LoginAsync([FromBody] LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return BadRequest();
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!passwordValid)
        {
            return BadRequest();
        }

        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            var code = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);

            var content = $"Nowe logowanie. Token uwierzytelniajacy - {code}";
            //// wysylka mailem
            //var smtpClient = new SmtpClient("dsadsa@gmail.com", "dsadsa");
            //smtpClient.Send("dsadsa@gmail.com", user.Email, $"Logowanie {DateTime.UtcNow.ToString()}", content);

            return Ok(new { requires2FA = true });
        }
        var roles = await _userManager.GetRolesAsync(user);
        var (token, jti, expiresAt) = _tokenService.CreateToken(user.Id, roles);
        await RecordAdminSessionAsync(user, roles, jti, expiresAt);

        user.LastLogin = DateTime.Now;

        await _userManager.UpdateAsync(user);

        return Ok(new { access_token = token, userId = user.Id });
    }


    [AllowAnonymous]
    [HttpPost("login2fa")]
    public async Task<ActionResult> Login2FAAsync([FromBody] Login2FADto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return BadRequest();
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Admin"))
        {
            return Forbid();
        }

        var valid = await _userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider, model.Code2FA);
        if (!valid)
        {
            return BadRequest();
        }

        var (token, jti, expiresAt) = _tokenService.CreateToken(user.Id, roles);
        await RecordAdminSessionAsync(user, roles, jti, expiresAt);
        return Ok(new { access_token = token });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
            await _adminsSessionsService.EndActiveSessionAsync(userId);

        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult> RegisterAsync([FromBody] RegisterDto model)
    {
        var user = new User
        {
            Email = model.Email,
            UserName = model.Username,
            TwoFactorEnabled = false
        };

        if (model.Password != model.ConfirmPassword)
        {
            return BadRequest();
        }

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        await _userManager.AddToRoleAsync(user, "User");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        var content = $"Nowe logowanie. Token = {token}, userId= {user.Id}";
        //// wysylka mailem
        //var smtpClient = new SmtpClient("dsadsa@gmail.com", "dsadsa");
        //smtpClient.Send("dsadsa@gmail.com", user.Email, $"Logowanie {DateTime.UtcNow.ToString()}", content);

        return Ok();
    }
    [AllowAnonymous]
    [HttpPost("confirm-account")]
    public async Task<IActionResult> CofirmEmail(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return BadRequest();
        }

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
        {
            return BadRequest();
        }

        return Ok();
    }
    [Authorize]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
    {
        if (string.IsNullOrEmpty(model.Email))
            return BadRequest();

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)

            return Ok();

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);


        return Ok(new
        {

            token,
            userId = user.Id
        });
    }
    [Authorize]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
    {
        if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Token) || string.IsNullOrEmpty(model.NewPassword))
            return BadRequest();

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return BadRequest();

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok();
    }


}