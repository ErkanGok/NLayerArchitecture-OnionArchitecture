using App.APINew.ExceptionHandlers;
using App.Application.Contracts.Caching;
using App.Caching;

namespace APP.APINew.Extensions;

public static class CacheExtensions
{
	public static IServiceCollection AddCacheExt(this IServiceCollection services)
	{
		services.AddSingleton<ICacheService, CacheService>();
		services.AddMemoryCache();

		return services;
	}
}
