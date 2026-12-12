
using Microsoft.EntityFrameworkCore;
using StepExpress.Application.Profiles;
using StepExpress.Application.Services.Implementatons;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure;
using StepExpress.Infrastructure.Data;
using StepExpress.Infrastructure.Repositories;

namespace StepExpress.WebAPI
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();



			/////////////////////+ swagger
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			////////////////////  ++ context
			builder.Services.AddDbContext<StepExpressDbContext>(options =>
			{
				options.UseSqlServer
				(builder.Configuration
				.GetConnectionString("DefaultConnection"));
			});


			//////////// + identity
			builder.Services
				.AddIdentityCore<ApplicationUser>()
				.AddEntityFrameworkStores<StepExpressDbContext>();

			builder.Services.AddScoped<IAuthService, AuthService>();


			////////////////  ++ services
			builder.Services.AddScoped<IDriverRepository, DriverRepository>();

			builder.Services.AddScoped<IDriverService, DriverService>();

			builder.Services.AddScoped<ITruckRepository, TruckRepository>();

			builder.Services.AddScoped<ITruckService, TruckService>();
			builder.Services.AddScoped<IRouteRepository, RouteRepository>();
			builder.Services.AddScoped<IRouteService, RouteService>();

			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

			builder.Services.AddAutoMapper( cf =>
			{
				  cf.AddProfile<DriverProfile>();
				  cf.AddProfile<TruckProfile>();
				  cf.AddProfile<RouteProfile>();
			});

			//////////////////

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
