using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StepExpress.Application.Services.Implementatons
{
	public class AuthService : IAuthService
	{

		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IMapper _mapper;

		private readonly IConfiguration _configuration;
		
		public AuthService(UserManager<ApplicationUser> userManager, 
			IMapper mapper, IConfiguration configuration)
		{
			_userManager = userManager;
			_mapper = mapper;
			_configuration = configuration;
		}

		public async Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password)
		{
			// email is unique check 

			var existingUser = await _userManager.FindByEmailAsync(user.Email);

			if (existingUser != null)
			{
				return IdentityResult.Failed(new IdentityError { Description = "Email is already in use." });
			}

			//mannual mapping 
			//ApplicationUser newUser = new ApplicationUser
			//{
			//	UserName = user.Email,
			//	Email = user.Email
			//};

			var newUser = _mapper.Map(user, new ApplicationUser());
			newUser.UserName = newUser.Email;

			var result = await _userManager.CreateAsync(newUser, password);
			return result;
		}



		public async Task<AuthResponseDTO> LoginUser(LoginDTO loginDto)
		{
			var user = await _userManager.FindByEmailAsync(loginDto.Email);

			AuthResponseDTO authResponse = new AuthResponseDTO();
			
			if (user == null)
			{
				authResponse.Message = "User not found.";
				return authResponse;
			}
			var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.PasswordHash);

			if (!isPasswordValid)
			{
				authResponse.Message = "Invalid password.";
				return authResponse;
			}
		


			return GenerateJwtToken(user);
		}







		private AuthResponseDTO GenerateJwtToken(ApplicationUser user)
		{
			var jwtKey = _configuration["Jwt:Key"];
			var issuer = _configuration["Jwt:Issuer"];
			var audience = _configuration["Jwt:Audience"];
			var expireMinutes = int.Parse(_configuration["Jwt:ExpirationInMinutes"]);
			var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes); // 9:51

			var claims = new List<Claim>
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id),
			new Claim(ClaimTypes.Email, user.Email),
			new Claim(ClaimTypes.Name, user.UserName)
		};

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

			var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer,
				audience,
				claims,
				expires: expiresAt,
				signingCredentials: credentials
			);

			var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

			return new AuthResponseDTO
			{
				Token = tokenString,
				ExpiresAt = expiresAt
			};
		}



	}
}
