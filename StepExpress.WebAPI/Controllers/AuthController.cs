using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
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
		public async Task<IActionResult> Login(LoginDTO loginDTO)
		{
			var isSuccessful = await _authService.LoginUser(loginDTO);
			if (!isSuccessful)
			{
				return Unauthorized();
			}
			return Ok();
		}	
	}
}
