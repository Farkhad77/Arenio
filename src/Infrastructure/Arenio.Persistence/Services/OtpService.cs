using Arenio.Application.Abstracts.Services;
using Arenio.Domain.Entities;
using Arenio.Persistence.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.Services
{
    public class OtpService : IOtpService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IEmailService _emailService;
        private readonly StackExchange.Redis.IDatabase _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ArenioDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _email;


        public OtpService(IConnectionMultiplexer redis,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor,
            ArenioDbContext context,
            UserManager<User> userManager,
            IEmailService email)
        {
            _redis = redis;
            _db = redis.GetDatabase();
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _userManager = userManager;
            _email = email;
        }
        private string GenerateOtpCode()
        {
            return new Random().Next(100000, 999999).ToString();
        }


        public async Task GenerateOtpByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email not provided.", nameof(email));

            var otp = GenerateOtpCode();


            await _db.StringSetAsync($"otp:email:{email}", otp, TimeSpan.FromMinutes(5));


            await _email.SendEmailAsync(
                email,
                "Your OTP Code",
                $"Your OTP code is {otp}. It will expire in 5 minutes."
            );
        }

        public async Task<bool> VerifyOtpByEmailAsync(string email, string otp)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp))
                return false;

            var cachedOtp = await _db.StringGetAsync($"otp:email:{email}");
            if (cachedOtp.IsNullOrEmpty)
                return false;

            if (cachedOtp == otp)
            {
                await _db.KeyDeleteAsync($"otp:email:{email}");
                return true;
            }

            return false;
        }


        public async Task GenerateOtpByUserIdAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || string.IsNullOrEmpty(user.Email))
                throw new Exception("User not found or email missing");

            var otp = GenerateOtpCode();
            await _db.StringSetAsync($"otp:user:{userId}", otp, TimeSpan.FromMinutes(5));


            await _email.SendEmailAsync(user.Email, "Your OTP Code", $"Your OTP is: {otp}");
        }

        public async Task<bool> VerifyOtpByUserIdAsync(string userId, string otp)
        {
            var cachedOtp = await _db.StringGetAsync($"otp:user:{userId}");
            if (cachedOtp.IsNullOrEmpty)
                return false;

            if (cachedOtp == otp)
            {
                await _db.KeyDeleteAsync($"otp:user:{userId}");
                return true;
            }

            return false;
        }
    }
}
