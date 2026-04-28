using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SocialMedia.Application.Dto;
using SocialMedia.Repository.Entity;
using SocialMedia.Repository.Repository.IRepository;
using SocialMedia.Repository.ResponseModel;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, IConfiguration config)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _config = config;
        }
        public async Task<LoginResponse> LoginAsync(LoginDto model)
        {
            var email = model.Email.Trim().ToLower();

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
                return new LoginResponse(false, "User not found");

            if (!user.IsActive)
                return new LoginResponse(false, "User is inactive");

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.Password
            );

            if (result != PasswordVerificationResult.Success)
                return new LoginResponse(false, "Invalid credentials");

            //  Generate JWT
            var token = GenerateJwtToken(user);

            return new LoginResponse(true, "Login successful", token);
        }

        //  JWT Token Method
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name ?? "")
        };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<ResponseDto> RegisterAsync(RegisterDto model)
        {
            //  Normalize email
            var email = model.Email.Trim().ToLower();

            //  Check if already exists
            var exists = await _userRepository.IsEmailExistsAsync(email);
            if (exists)
                return new ResponseDto(false, "Email already registered");

            //  Create user
            var user = new User
            {
                Name = model.Name,
                Email = email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            //  Hash password
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            //  Save user
            await _userRepository.AddAsync(user);

            return new ResponseDto(true, "User registered successfully");
        }
    }
}
