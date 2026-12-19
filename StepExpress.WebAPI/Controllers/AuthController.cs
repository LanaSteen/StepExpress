using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RoleDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;

namespace StepExpress.WebAPI.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost]
		public async Task<IActionResult> Register(RegisterDTO registerDTO)
		{
			var result = await _authService.RegisterUserAsync(registerDTO, registerDTO.PasswordHash);
			if (!result.Succeeded)
			{
				return BadRequest(result.Errors);
			}
			return Ok(result);
		}

	
		[HttpPost]
		public async Task<IActionResult> CreateSuperAdmin(SuperAdminDTO dto)
		{
			await _authService.CreateSuperAdminAsync(dto);
			return Ok("Super Admin created successfully.");
		}

		[HttpPost]
		public async Task<IActionResult> Login(LoginDTO loginDTO)
		{
			var authResponse = await _authService.LoginUser(loginDTO);
			if (authResponse.Token == null)
			{
				return Unauthorized(authResponse.Message);
			}
			return Ok(authResponse);
		}

		[HttpPost]
		public async Task<IActionResult> RefreshToken(RefreshTokenDTO refreshTokenDTO)
		{
			var authResponse = await _authService.RefreshTokenAsync(refreshTokenDTO);
			if (authResponse.Token == null)
			{
				return Unauthorized(authResponse.Message);
			}
			return Ok(authResponse);
		}
	}
}
