using DomainLayer.Model;
using DomainLayer.Response;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RepositoryLayer.IRepository;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Service
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly string _jwtKey;

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _jwtKey = config["Jwt:Key"];
        }

        // hash password
        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }

        public async Task<AuthResponse> Register(RegisterRequest req)
        {
            var existing = await _userRepo.GetByEmail(req.Email);
            if (existing != null)
                return new AuthResponse { Success = false, Message = "Email already exists" };

            var user = new User
            {
                Email = req.Email,
                PasswordHash = Hash(req.Password)
            };

            await _userRepo.Create(user);

            return new AuthResponse { Success = true, Message = "Registered successfully" };
        }

        public async Task<AuthResponse> Login(LoginRequest req)
        {
            var user = await _userRepo.GetByEmail(req.Email);
            if (user == null || user.PasswordHash != Hash(req.Password))
                return new AuthResponse { Success = false, Message = "Invalid credentials" };

            var token = GenerateToken(user);
            return new AuthResponse { Success = true, Token = token, Message = "Login successful" };
        }

        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("uid", user.Id)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
