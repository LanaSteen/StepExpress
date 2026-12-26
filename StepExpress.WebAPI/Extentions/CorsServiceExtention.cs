namespace StepExpress.WebAPI.Extentions
{
	public static class CorsServiceExtention
	{
		public static IServiceCollection AddCorsServices(this IServiceCollection services)
		{
			services.AddCors(options =>

				options.AddPolicy("AllowAll", policy =>
				{
					policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
				})
			);
			return services;
		}
	}
}
