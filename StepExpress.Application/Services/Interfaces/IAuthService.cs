using Microsoft.AspNetCore.Identity;
using StepExpress.Domain.Models.DTOs.RoleDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
	public interface IAuthService
	{
		Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password);
		Task<AuthResponseDTO> LoginUser(LoginDTO loginDto);
		Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDto);

		Task CreateSuperAdminAsync(SuperAdminDTO dto);
		Task<ApplicationUser> GetUserByEmail(UserEmailDTO email);
	}
}
