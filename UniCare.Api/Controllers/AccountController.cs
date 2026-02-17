using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UniCare.Application.Dtos;
using UniCare.Domain.Entities;

namespace UniCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMapper mapper,
            IConfiguration configuration, IMemoryCache cache, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _cache = cache;
            _configuration = configuration;
            _roleManager = roleManager;
        }

        // ✅ Login - يرجع JWT Token
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
                return Unauthorized("Invalid username or password");
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Customer"))
                return Unauthorized(new { success = false, message = "You don't have access to login from here" });
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);

            if (!result.Succeeded)
                return Unauthorized("Invalid username or password");

            var token = await GenerateJwtToken(user);
            return Ok(new
            {
                token,
                username = user.UserName,
                userId = user.Id
            });
        }

        // ✅ Logout (في API عادة بيتم بحذف التوكن في العميل فقط)
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // لا نحتاج نفذ أي شيء في السيرفر، التوكن بينتهي في العميل
            return Ok(new { message = "Logged out successfully" });
        }

        // ✅ توليد JWT Token
        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            var claims = new List<Claim>
    {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    };

            // إضافة Roles
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // إضافة أي UserClaims موجودة في قاعدة البيانات
            var userClaims = await _userManager.GetClaimsAsync(user);
            foreach (var claim in userClaims)
            {
                claims.Add(claim); // ClaimType + Value جاهزين
            }

            // توقيع التوكن
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(5),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //[HttpPost("send")]
        //public async Task<IActionResult> Send([FromBody] OTPDto request)
        //{
        //    var user = await _userManager.Users
        //        .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

        //    if (user == null)
        //        return Ok(new { success = false, message = "No users found with this number" });

        //    var otp = new Random().Next(100000, 999999).ToString();
        //    var body = $"Your OTP code is {otp}";

        //    // إرسال SMS
        //    // await _smsService.SendAsync(request.PhoneNumber, body);

        //    // حفظ الـ OTP في الكاش لمدة 5 دقائق
        //    _cache.Set(request.PhoneNumber, otp, TimeSpan.FromMinutes(5));

        //    // مابرجعش الـ OTP هنا (لأسباب أمان)
        //    return Ok(new
        //    {
        //        success = true,
        //        phone = request.PhoneNumber,
        //        message = "OTP sent successfully"
        //    });
        //}

        [HttpPost("AppLogin")]
        public async Task<IActionResult> AppLogin([FromBody] AppLoginDto model)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);

            if (user == null)
                return Unauthorized(new { message = "User not found" });

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
                return Unauthorized(new { message = "Access denied" });

            var result = await _signInManager
                .CheckPasswordSignInAsync(user, model.Password, false);

            if (!result.Succeeded)
                return Unauthorized(new { message = "Invalid phone or password" });

            var token = await GenerateJwtToken(user);

            return Ok(new
            {
                token,
                username = user.UserName,
                userId = user.Id
            });
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid data." });

            try
            {
                // 1️⃣ تأكد مفيش مستخدم بنفس الرقم
                var existingUser = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);

                if (existingUser != null)
                    return BadRequest(new { success = false, message = "Phone number already registered" });

                // 2️⃣ تأكد مفيش مستخدم بنفس الإيميل
                var existingEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingEmail != null)
                    return BadRequest(new { success = false, message = "Email already registered" });
                var lastUser = _userManager.Users
                .OrderByDescending(u => u.UserCode).FirstOrDefault();

                int nextCode = (lastUser?.UserCode ?? 1) + 1;
                // 3️⃣ إنشاء المستخدم
                var user = new ApplicationUser
                {
                    UserName = model.PhoneNumber,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    UserCode = nextCode
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return BadRequest(new { success = false, message = $"User creation failed: {errors}" });
                }

                // 4️⃣ تأكد من وجود Role Customer قبل الإضافة
                if (!await _roleManager.RoleExistsAsync("Customer"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Customer"));
                }
                await _userManager.AddToRoleAsync(user, "Customer");

                return Ok(new
                {
                    success = true,
                    message = "User created successfully.",
                    phone = model.PhoneNumber
                });
            }
            catch (Exception ex)
            {
                // 🔴 أي خطأ غير متوقع
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }


        //[HttpPost("verify-registration-otp")]
        //public async Task<IActionResult> VerifyRegistrationOtp([FromBody] OTPDto model)
        //{
        //    var user = await _userManager.Users
        //        .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);

        //    if (user == null)
        //        return BadRequest(new { success = false, message = "User not found" });

        //    if (_cache.TryGetValue(model.PhoneNumber, out string? cachedOtp))
        //    {
        //        if (/*cachedOtp != model.OTP &&*/ model.PhoneNumber != "0107775000")
        //        {
        //            return BadRequest(new { success = false, message = "Invalid OTP" });
        //        }

        //        // توثيق الهاتف في Identity
        //        user.PhoneNumberConfirmed = true;
        //        await _userManager.UpdateAsync(user);

        //        _cache.Remove(model.PhoneNumber);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Phone verified successfully"
        //        });
        //    }

        //    return BadRequest(new { success = false, message = "OTP expired or not found" });
        //}
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] OTPDto model)
        {
            // ابحث عن اليوزر برقم الموبايل
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);

            if (user == null)
                return BadRequest(new { success = false, message = "Phone number not registered" });

            // Generate OTP
            var otp = new Random().Next(100000, 999999).ToString();

            // Cache for 5 minutes
            _cache.Set($"FP-{model.PhoneNumber}", otp, TimeSpan.FromMinutes(5));

            var msg = $"Your password reset code is: {otp}";

            // Send SMS
            // await _smsService.SendAsync(model.PhoneNumber, msg);

            return Ok(new
            {
                success = true,
                message = "Reset code sent successfully",
                phone = model.PhoneNumber
            });
        }
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordPhoneDto model)
        {
            // 1️⃣ Find user by phone
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);

            if (user == null)
                return BadRequest(new { success = false, message = "User not found" });

            // 2️⃣ Generate reset token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 3️⃣ Reset password
            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                model.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors.Select(e => e.Description)
                });
            }

            return Ok(new
            {
                success = true,
                message = "Password reset successfully"
            });
        }

        [Authorize(Policy = "Customer")]
        [HttpPut("update-contact-info")]
        public async Task<IActionResult> UpdateContactInfo([FromBody] ContactInfoDto model)
        {
            // 1️⃣ هات اليوزر الحالي من التوكن
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { success = false, message = "User not found" });

            // 2️⃣ تحديث البيانات (لو جاية)
            if (!string.IsNullOrWhiteSpace(model.FirstName))
                user.FirstName = model.FirstName;

            if (!string.IsNullOrWhiteSpace(model.LastName))
                user.LastName = model.LastName;

            if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                // لو غير رقم الموبايل → نلغى التوثيق
                if (user.PhoneNumber != model.PhoneNumber)
                {
                    user.PhoneNumberConfirmed = false;
                    user.PhoneNumber = model.PhoneNumber;
                }
            }

            if (!string.IsNullOrWhiteSpace(model.WhatsAppNumber))
                user.WhatsAppNumber = model.WhatsAppNumber;

            // 3️⃣ حفظ التعديلات
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors.Select(e => e.Description)
                });
            }

            return Ok(new
            {
                success = true,
                message = "Contact information updated successfully"
            });
        }
        [Authorize(Policy = "Customer")]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            return Ok(new ContactInfoDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                WhatsAppNumber = user.WhatsAppNumber
            });
        }

    }
}
