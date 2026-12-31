using JetWay.Business.Services.Interfaces;
using System.Security.Claims;
using System.Text;
using JetWay.Business.DTOs;
using JetWay.Business.Helpers;
using JetWay.Business.Settings;
using JetWay.DataAccess;
using JetWay.Entities;
using JetWay.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JetWay.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(AppDbContext context, IOptions<JwtSettings> jwtOptions)
        {
            _context = context;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            string email = dto.Email.Trim().ToLower();

            bool exists = await _context.Users.AnyAsync(u => u.Email == email);

            if (exists)
            {
                return null;
            }

            User user = new User
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = email,
                Phone = dto.Phone.Trim(),
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                Role = UserRole.Customer
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreateResponse(user);
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            string email = dto.Email.Trim().ToLower();

            User? user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return null;
            }

            bool passwordIsCorrect = PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash);

            if (!passwordIsCorrect)
            {
                return null;
            }

            return CreateResponse(user);
        }

        public async Task<UserDto?> GetUserAsync(int userId)
        {
            User? user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return null;
            }

            return CreateUserDto(user);
        }

        private static UserDto CreateUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role.ToString()
            };
        }

        private AuthResponseDto CreateResponse(User user)
        {
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes);

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                }),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            JsonWebTokenHandler handler = new JsonWebTokenHandler();
            string token = handler.CreateToken(descriptor);

            return new AuthResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = CreateUserDto(user)
            };
        }
    }
}
