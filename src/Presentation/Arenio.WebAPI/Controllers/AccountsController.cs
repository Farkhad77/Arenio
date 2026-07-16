using Arenio.Application.Abstracts.Services;
using Arenio.Application.DTOs.EmailDtos;
using Arenio.Application.DTOs.UserDtos;
using Arenio.Application.Settings;
using Arenio.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Net;
using System.Text.Json;

namespace Arenio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private IUserService _userService { get; }
        private readonly IDistributedCache _cache;
        private UserManager<Domain.Entities.User> _userManager;
        private readonly IEmailService _emailService;
        private readonly IOtpService _otpService;
        private readonly IDatabase _db;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountsController(IUserService userService, IDistributedCache cache, UserManager<User> userManager,
            IEmailService emailService, IOtpService otpService, IConnectionMultiplexer redis, RoleManager<IdentityRole> roleManager)
        {
            _userService = userService;
            _cache = cache;
            _userManager = userManager;
            _emailService = emailService;
            _otpService = otpService;
            _db = redis.GetDatabase();
            _roleManager = roleManager;


        }
        [HttpPost("create")]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var result = await _userService.RegisterAsync(dto);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpPost("login")]
        [ProducesResponseType(typeof(BaseResponse<TokenResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var result = await _userService.Login(dto);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("refresh token")]
        [Authorize]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest dto)
        {
            var result = await _userService.RefreshTokenAsync(dto);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("confirm-email")]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto dto)
        {

            var isValid = await _otpService.VerifyOtpByEmailAsync(dto.Email, dto.OtpCode);
            if (!isValid)
                return BadRequest(new BaseResponse<string>("Invalid or expired OTP", HttpStatusCode.BadRequest));


            var pendingData = await _db.StringGetAsync($"pendinguser:{dto.Email}");
            if (pendingData.IsNullOrEmpty)
                return NotFound(new BaseResponse<string>("Pending registration not found", HttpStatusCode.NotFound));

            var pendingUser = JsonSerializer.Deserialize<Application.DTOs.UserDtos.PendingUserDto>(pendingData);


            var newUser = new User
            {
                UserName = pendingUser.Email,
                Email = pendingUser.Email,
                FullName = pendingUser.FullName,
                PhoneNumber = pendingUser.PhoneNumber,
                
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(newUser, pendingUser.Password);


            var defaultRole = "User";
            if (!await _roleManager.RoleExistsAsync(defaultRole))
                await _roleManager.CreateAsync(new IdentityRole(defaultRole));

            await _userManager.AddToRoleAsync(newUser, defaultRole);


            await _db.KeyDeleteAsync($"pendinguser:{dto.Email}");

            return Ok(new BaseResponse<string>("Email confirmed successfully. User created.", HttpStatusCode.OK));
        }



        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(
     [FromServices] IDistributedCache cache,
     [FromServices] UserManager<User> userManager)
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
                return BadRequest("Token not found");

            // Access Token-i blacklist-ə əlavə et
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60) // Access token müddəti qədər
            };
            await cache.SetStringAsync($"blacklist_access_{token}", "true", options);

            // User-i tap (id-ni claim-lərdən oxuya bilərik)
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("id")?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                var user = await userManager.FindByIdAsync(userId);
                if (user != null && !string.IsNullOrEmpty(user.RefreshToken))
                {
                    // Refresh token-i də blacklist-ə at
                    var refreshOptions = new DistributedCacheEntryOptions
                    {
                        AbsoluteExpiration = user.RefreshTokenExpiryDate // refresh token expiry ilə uyğun
                    };

                    await cache.SetStringAsync($"blacklist_refresh_{user.RefreshToken}", "true", refreshOptions);

                    // DB-də refresh tokeni silmək də yaxşı təcrübədir
                    user.RefreshToken = null;
                    user.RefreshTokenExpiryDate = null;
                    await userManager.UpdateAsync(user);
                }
            }

            return Ok(new { message = "Logged out successfully" });
        }

    }
}
