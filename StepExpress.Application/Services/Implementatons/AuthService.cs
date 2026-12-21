using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RoleDTOs;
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

		public async Task<ApplicationUser> GetUserByEmail(UserEmailDTO dto)
		{
			return await _userManager.FindByEmailAsync(dto.Email);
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


			//  user update
			var response = await GenerateJwtToken(user);
			await _userManager.UpdateAsync(user);

			return response;
		}




		public async Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDto)
		{
			AuthResponseDTO authResponse = new AuthResponseDTO();

			if(string.IsNullOrEmpty(refreshTokenDto.RefreshToken))
			{
				authResponse.Message = "Refresh token is required.";
				return authResponse;
			}

			var user = await _userManager.Users.FirstOrDefaultAsync<ApplicationUser>(u => u.RefreshToken == refreshTokenDto.RefreshToken);

			if (user == null)
			{
				authResponse.Message = "Invalid refresh token.";
				return authResponse;
			}

			if (user.RefreshTokenExpireTime < DateTime.UtcNow)
			{
				authResponse.Message = "Refresh token has expired.";
				return authResponse;
			}
			  
			if(user.RefreshTokenExpireTime < DateTime.UtcNow + TimeSpan.FromMinutes(60))
			{
				user.RefreshTokenExpireTime = DateTime.UtcNow.AddDays(7); // Extend the refresh token expiration time (e.g., 7 days from now)
				await _userManager.UpdateAsync(user);
			}

			var response = await GenerateJwtToken(user);
			await _userManager.UpdateAsync(user);
			return response;
		}



		private async Task<AuthResponseDTO> GenerateJwtToken(ApplicationUser user)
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

			var roles = await _userManager.GetRolesAsync(user);
			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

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

			var refreshToken = Guid.NewGuid().ToString(); // Generate a new refresh token
			user.RefreshToken = refreshToken;
			user.RefreshTokenExpireTime = DateTime.UtcNow.AddDays(7); // Set refresh token expiration time (e.g., 7 days from now)
			//user.RefreshTokenExpireTime = DateTime.UtcNow.AddMinutes(55);

			return new AuthResponseDTO
			{
				Token = tokenString,
				ExpiresAt = expiresAt,
				RefreshToken = refreshToken,
				RefreshTokenExpireTime = user.RefreshTokenExpireTime ?? DateTime.UtcNow.AddDays(7),
			};
		}




		public async Task CreateSuperAdminAsync(SuperAdminDTO dto)
		{
			var secretKey = _configuration["SuperAdmin:SecretKey"];
			if (string.IsNullOrWhiteSpace(secretKey))
			{
				throw new Exception("Key is not found");
			}
			if(dto.Secret != secretKey)
			{
				throw new Exception("Secret word is not correct");
			}

			var superAdmins = await _userManager.GetUsersInRoleAsync("SuperAdmin");

			if (superAdmins.Any())
			{
				throw new Exception("Super Admin is already registered");
			}

			/// email check 
			var existingUser = await _userManager.FindByEmailAsync(dto.Email);

			if (existingUser != null)
			{
				throw new Exception("Email is already in use.");
			}
			


			var user = new ApplicationUser
			{
				UserName = dto.Email,
				Email = dto.Email
			};


			var creatUser = await _userManager.CreateAsync(user, dto.Password);

			if (!creatUser.Succeeded)
			{
				throw new Exception("Uer could not create");
			}

			var createRole = await _userManager.AddToRoleAsync(user, "SuperAdmin");

		

			if (!createRole.Succeeded)
			{

				await _userManager.DeleteAsync(user);
				throw new Exception("Uer could not create");
			}


		}




	}
}
