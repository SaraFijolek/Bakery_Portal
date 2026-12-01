using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication2.DTO;
using WebApplication2.Properties.Services.Interfaces;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;
        private readonly IWebHostEnvironment _env;

        public UsersController(IUserService userService, ILogger<UsersController> logger, IWebHostEnvironment env)
        {
            _userService = userService;
            _logger = logger;
            _env = env;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> GetUsers([FromQuery] UserQueryDto query)
        {

            if (query.PageSize > 100) query.PageSize = 100;
            if (query.PageSize < 1) query.PageSize = 10;
            if (query.Page < 1) query.Page = 1;

            var result = await _userService.GetUsersAsync(query);

            if (result.Success)
                return StatusCode(result.StatusCode, result.Data);

            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult> GetUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user ID",
                    errors = new List<string> { "User ID cannot be null or empty" }
                });

            var result = await _userService.GetUserByIdAsync(id);

            if (result.Success)
                return StatusCode(result.StatusCode, result.Data);

            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateUser([FromBody] UserCreateDto userCreateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed",
                    errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });

            var result = await _userService.CreateUserAsync(userCreateDto);

            if (result.Success)
            {
                _logger.LogInformation("User created (ID: {UserId})", result.Data?.UserId);
                return StatusCode(result.StatusCode, result.Data);
            }

            _logger.LogWarning("User creation failed for email={Email}: {Message}", userCreateDto.Email, result.Message);
            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult> UpdateUser(string id, [FromBody] UserUpdateDto userUpdateDto)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user ID",
                    errors = new List<string> { "User ID cannot be null or empty" }
                });

            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed",
                    errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
                });

            var result = await _userService.UpdateUserAsync(id, userUpdateDto);

            if (result.Success)
            {
                _logger.LogInformation("User updated (ID: {UserId})", id);
                return StatusCode(result.StatusCode, new
                {
                    success = true,
                    message = result.Message,
                    data = result.Data
                });
            }

            _logger.LogWarning("User update failed (ID: {UserId}): {Message}", id, result.Message);
            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult> DeleteUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user ID",
                    errors = new List<string> { "User ID cannot be null or empty" }
                });

            var result = await _userService.DeleteUserAsync(id);

            if (result.Success)
            {
                _logger.LogInformation("User deleted (ID: {UserId})", id);
                return StatusCode(result.StatusCode, new
                {
                    success = true,
                    message = result.Message,
                    data = result.Data
                });
            }

            _logger.LogWarning("User deletion failed (ID: {UserId}): {Message}", id, result.Message);
            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult> UpdateUserStatus(string id, [FromBody] bool isActive)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user ID",
                    errors = new List<string> { "User ID cannot be null or empty" }
                });

            var result = await _userService.UpdateUserStatusAsync(id, isActive);

            if (result.Success)
            {
                _logger.LogInformation("User status updated (ID: {UserId}) -> IsActive={IsActive}", id, isActive);
                return StatusCode(result.StatusCode, new
                {
                    success = true,
                    message = result.Message,
                    data = result.Data
                });
            }

            _logger.LogWarning("User status update failed (ID: {UserId}): {Message}", id, result.Message);
            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }


        [HttpPost("{id}/avatar")]
        [Authorize(Roles = "Admin,User")]
        [RequestSizeLimit(5_000_000)]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> UploadAvatar(
            string id,
            IFormFile avatar)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (currentUserId != id && !User.IsInRole("Admin"))
                return Forbid();

            if (avatar == null || avatar.Length == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Nie wybrano pliku."
                });
            }

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var ext = Path.GetExtension(avatar.FileName).ToLowerInvariant();

            if (!allowed.Contains(ext))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Dozwolone formaty: JPG, PNG, WEBP."
                });
            }

            var webRoot = _env.WebRootPath ??
                Path.Combine(_env.ContentRootPath, "wwwroot");

            var dir = Path.Combine(webRoot, "avatars");

            Directory.CreateDirectory(dir);

            var fileName = $"{id}_{Guid.NewGuid():N}{ext}";

            var filePath = Path.Combine(dir, fileName);

            await using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await avatar.CopyToAsync(stream);
            }

            var url = $"/avatars/{fileName}";

            var result = await _userService.UpdateAvatarAsync(id, url);

            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = "Zdjęcie profilowe zostało zapisane.",
                    avatarUrl = url
                });
            }

            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }


    }
}