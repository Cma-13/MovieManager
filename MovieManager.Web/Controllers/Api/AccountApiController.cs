using MovieManager.Web.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers.Api
{
    /// <summary>
    /// The JSON equivalent of Controllers/AccountController.cs. A browser form
    /// posts to /Account/Login and gets an HTML redirect back; these endpoints
    /// accept the same credentials and return JSON instead, so the login flow
    /// is testable with any HTTP client (Postman, curl, etc.). Both ultimately call the same
    /// Identity SignInManager, so a login here sets the exact same auth
    /// cookie and is honoured by every other controller in the app.
    /// </summary>
    [ApiController]
    [Route("api/account")]
    [Produces("application/json")]
    public class AccountApiController : ControllerBase
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountApiController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        /// <summary>
        /// GET /api/account/me — lets a caller check "is anyone logged in?"
        /// using only the auth cookie, without sending credentials again.
        /// </summary>
        [HttpGet("me")]
        [AllowAnonymous]
        public IActionResult Me()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Unauthorized();
            }

            return Ok(new UserResponseDto { Email = User.Identity.Name ?? string.Empty });
        }

        /// <summary>
        /// POST /api/account/login
        /// Body: { "email": "...", "password": "..." }
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<UserResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            // [ApiController] already ran [Required]/[EmailAddress] on LoginRequestDto
            // before this method body even starts — an empty or malformed email/password
            // never reaches this line at all; it gets an automatic 400 response instead.

            var result = await _signInManager.PasswordSignInAsync(
                request.Email, request.Password, isPersistent: true, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                var message = result.IsLockedOut
                    ? "This account is temporarily locked after too many failed attempts."
                    : "Incorrect email or password.";
                return Unauthorized(new { message });
            }

            return Ok(new UserResponseDto { Email = request.Email });
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<UserResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            var user = new IdentityUser { UserName = request.Email, Email = request.Email };
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var message = string.Join(" ", result.Errors.Select(e => e.Description));
                return BadRequest(new { message });
            }

            await _signInManager.SignInAsync(user, isPersistent: true);
            return Ok(new UserResponseDto { Email = request.Email });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return NoContent();
        }
    }
}
