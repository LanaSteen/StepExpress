using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementatons
{
	public class AuthService : IAuthService
	{

		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IMapper _mapper;
		
		public AuthService(UserManager<ApplicationUser> userManager, IMapper mapper)
		{
			_userManager = userManager;
			_mapper = mapper;
		}

		public async Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password)
		{
			// email is unique check 

			var existingUser = await _userManager.FindByEmailAsync(user.Email);

			if (existingUser != null)
			{
				return IdentityResult.Failed(new IdentityError { Description = "Email is already in use." });
			}

			//need to change mannual mapping 
			var newUser = _mapper.Map(user, new ApplicationUser());

			var result = await _userManager.CreateAsync(newUser, password);
			return result;
		}



		public async Task<bool> LoginUser(LoginDTO loginDto)
		{
			var user = await _userManager.FindByEmailAsync(loginDto.Email);
			if (user == null)
			{
				return false;
			}

			return await _userManager.CheckPasswordAsync(user, loginDto.PasswordHash);
		}


		


	}
}
