using App.APINew.Filters;

namespace APP.APINew.Extensions;

public static class SwaggerExtensions
{
	public static IServiceCollection AddSwaggerExt(this IServiceCollection services)
	{
		services.AddSwaggerGen(c =>
		{
			c.SwaggerDoc("v1", new() { Title = "App.APINew", Version = "1" });
		});
		return services;
	}


	public static IApplicationBuilder UseSwaggerExt(this IApplicationBuilder app)
	{
		app.UseSwagger();
		app.UseSwaggerUI();

		return app;
	}
}
