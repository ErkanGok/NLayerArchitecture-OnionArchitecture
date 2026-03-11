using App.APINew.Filters;

namespace APP.APINew.Extensions
{
	public static class ConfigurePipelineExtensions
	{
		public static IApplicationBuilder UseConfigurePipelineExt(this WebApplication app)
		{
			//exception handler eklendi.
			app.UseExceptionHandler(x => { });

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwaggerExt();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();

			return app;
		}
	}
}
