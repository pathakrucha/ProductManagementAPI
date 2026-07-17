using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Domain.Entities;
using ProductManagementAPI.Infrastructure.Identity;

namespace ProductManagementAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;

        public AuthController(
            ITokenService tokenService,
            IUserRepository userRepository,
            IPasswordService passwordService)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
            _passwordService = passwordService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            var existingUser = await _userRepository.GetByUsernameAsync(request.Username);

            if (existingUser != null)
            {
                return BadRequest("Username already exists.");
            }

            var user = new User
            {
                Username = request.Username,
                PasswordHash = _passwordService.HashPassword(request.Password),
                Role = request.Role
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);

            if (user == null)
            {
                return Unauthorized("Invalid Username or Password");
            }

            bool isPasswordValid = _passwordService.VerifyPassword(
                request.Password,
                user.PasswordHash);

            if (!isPasswordValid)
            {
                return Unauthorized("Invalid Username or Password");
            }

            var accessToken = _tokenService.GenerateToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            refreshToken.UserId = user.Id;

            user.RefreshTokens.Add(refreshToken);

            await _userRepository.SaveChangesAsync();

            return Ok(new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            });
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken);

            if (user == null)
            {
                return Unauthorized("Invalid refresh token.");
            }

            var oldRefreshToken = user.RefreshTokens
                .First(x => x.Token == request.RefreshToken);

            // 👇 Add these lines here
            if (!oldRefreshToken.IsActive)
            {
                return Unauthorized("Refresh token has expired or has been revoked.");
            }

            oldRefreshToken.Revoked = DateTime.UtcNow;

            var newRefreshToken = _tokenService.GenerateRefreshToken();
            newRefreshToken.UserId = user.Id;

            user.RefreshTokens.Add(newRefreshToken);

            await _userRepository.SaveChangesAsync();

            var accessToken = _tokenService.GenerateToken(user);

            return Ok(new RefreshTokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutRequestDto request)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken);

            if (user == null)
            {
                return Unauthorized("Invalid refresh token.");
            }

            var refreshToken = user.RefreshTokens
                .FirstOrDefault(x => x.Token == request.RefreshToken);

            if (refreshToken == null)
            {
                return Unauthorized("Refresh token not found.");
            }

            if (!refreshToken.IsActive)
            {
                return BadRequest("Refresh token is already revoked or expired.");
            }

            refreshToken.Revoked = DateTime.UtcNow;

            await _userRepository.SaveChangesAsync();

            return Ok("Logout successful.");
        }

    }
}