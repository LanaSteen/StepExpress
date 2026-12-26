using Microsoft.OpenApi;

namespace StepExpress.WebAPI.Extentions
{
	public static class SwaggerServiceExtention
	{
		public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
		{
			services.AddEndpointsApiExplorer();
			//builder.Services.AddSwaggerGen();
			/////  added for auth
			services.AddSwaggerGen(options =>
			{
				options.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "StepExpress API",
					Version = "v1"
				});

				/////   added for summery xml
				var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
				var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
				options.IncludeXmlComments(xmlPath);
				/////

				options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					In = ParameterLocation.Header,
					Description = "Please enter a valid token",
					Name = "Authorization",
					Type = SecuritySchemeType.Http,
					BearerFormat = "JWT",
					Scheme = "Bearer"
				});
				options.AddSecurityRequirement(document =>

					new OpenApiSecurityRequirement
					{
						[new OpenApiSecuritySchemeReference(
							 "Bearer",
							 document)] = []
					});

			});

			return services;
		}
	}
}