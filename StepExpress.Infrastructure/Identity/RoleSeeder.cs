using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StepExpress.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure.Identity
{
	public static class RoleSeeder 
	{

		public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
		{

			var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

			var roles = Enum.GetNames<Role>();

			foreach (var role in roles)
			{
				if(!await roleManager.RoleExistsAsync(role))
				{
					await roleManager.CreateAsync(new IdentityRole(role));
				}
			}
		}
	}
}
