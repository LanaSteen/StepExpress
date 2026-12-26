using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using StepExpress.Application.Services.Implementatons;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure.Data;
using System.Text;

namespace StepExpress.WebAPI.Extentions
{
	public static class AuthServiceExtention
	{
		public static IServiceCollection AddAuthServices(this IServiceCollection services, IConfiguration configuration)
		{
			services
				.AddIdentityCore<ApplicationUser>()
				.AddRoles<IdentityRole>()
				.AddEntityFrameworkStores<StepExpressDbContext>();

			services.AddScoped<IAuthService, AuthService>();

			////// added for jwt validation
			var jwtKey = configuration["Jwt:Key"];
			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			}).AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = configuration["Jwt:Issuer"],
					ValidAudience = configuration["Jwt:Audience"],
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
				};
			});
			return services;
		}
	}
}
