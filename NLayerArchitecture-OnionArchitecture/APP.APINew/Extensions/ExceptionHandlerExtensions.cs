using App.APINew.ExceptionHandlers;
using App.APINew.Filters;

namespace APP.APINew.Extensions;

public static class ExceptionHandlerExtensions
{
	public static IServiceCollection AddExceptionHandlerExt(this IServiceCollection services)
	{
		services.AddExceptionHandler<CriticalExceptionHandler>();
		services.AddExceptionHandler<GlobalExceptionHandler>();

		return services;
	}
}
