
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HamroBazar.Data;
using HamroBazar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HamroBazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly HamroBazarDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthController(
            HamroBazarDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        // REGISTER FARMER / BUYER
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = request.Email.Trim().ToLowerInvariant();

            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (emailExists)
                return BadRequest(new
                {
                    message = "Email already registered."
                });

            var roleName = request.Role.Trim();

            if (roleName != "Farmer" && roleName != "Buyer")
                return BadRequest(new
                {
                    message = "Only Farmer and Buyer registration is allowed."
                });

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == roleName);

            if (role == null)
                return BadRequest(new
                {
                    message = $"{roleName} role does not exist in database."
                });

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    FullName = request.FullName.Trim(),
                    Email = email,
                    PhoneNumber = request.PhoneNumber?.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = _passwordHasher.HashPassword(
                    user, request.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var userRole = new UserRole
                {
                    UserId = user.UserId,
                    RoleId = role.RoleId,
                    AssignedAt = DateTime.UtcNow
                };

                _context.UserRoles.Add(userRole);

                if (roleName == "Farmer")
                {
                    var farmerProfile = new FarmerProfile
                    {
                        UserId = user.UserId,
                        FarmName = request.FarmName,
                        FarmAddress = request.FarmAddress,
                        District = request.District,
                        Province = request.Province,
                        Description = request.Description,
                        VerificationStatus = "Pending",
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.FarmerProfiles.Add(farmerProfile);
                }
                else
                {
                    var buyerProfile = new BuyerProfile
                    {
                        UserId = user.UserId,
                        BuyerType = request.BuyerType,
                        BusinessName = request.BusinessName,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.BuyerProfiles.Add(buyerProfile);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Registration successful.",
                    userId = user.UserId,
                    fullName = user.FullName,
                    email = user.Email,
                    role = roleName
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // LOGIN
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });

            if (!user.IsActive)
                return Unauthorized(new
                {
                    message = "Your account is inactive."
                });

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });

            var roles = user.UserRoles
                .Select(ur => ur.Role.RoleName)
                .ToList();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var jwtSettings = _configuration.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var expiryMinutes = int.Parse(
                jwtSettings["ExpiryMinutes"] ?? "60");

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                message = "Login successful.",
                token = jwtToken,
                user = new
                {
                    user.UserId,
                    user.FullName,
                    user.Email,
                    roles
                }
            });
        }
    }

    // REGISTRATION REQUEST
    public class RegisterRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MinLength(8)]
        public string Password { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string Role { get; set; } = string.Empty;

        public string? FarmName { get; set; }
        public string? FarmAddress { get; set; }
        public string? District { get; set; }
        public string? Province { get; set; }
        public string? Description { get; set; }

        public string? BuyerType { get; set; }
        public string? BusinessName { get; set; }
    }

    // LOGIN REQUEST
    public class LoginRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Password { get; set; } = string.Empty;
    }
}
