using StepExpress.Application.Profiles;
using StepExpress.Application.Services.Implementatons;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Infrastructure;
using StepExpress.Infrastructure.FileStorage;
using StepExpress.Infrastructure.Repositories;

namespace StepExpress.WebAPI.Extentions
{
	public static class ApplicationServiceExtention
	{
		public static IServiceCollection AddApplicationServices(this IServiceCollection services)
		{
			services.AddScoped<IDriverRepository, DriverRepository>();

			services.AddScoped<IDriverService, DriverService>();

			services.AddScoped<ITruckRepository, TruckRepository>();

			services.AddScoped<ITruckService, TruckService>();
			services.AddScoped<IRouteRepository, RouteRepository>();
			services.AddScoped<IRouteService, RouteService>();

			services.AddScoped<IUnitOfWork, UnitOfWork>();

			services.AddAutoMapper(cf =>
			{
				cf.AddProfile<DriverProfile>();
				cf.AddProfile<TruckProfile>();
				cf.AddProfile<RouteProfile>();
				cf.AddProfile<UserProfile>();
			});

			var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"); // ???

			services.AddScoped<IFileStorageService>(sp => new LocalFileStorageService(webRootPath));

			return services;
		}
	}
}
