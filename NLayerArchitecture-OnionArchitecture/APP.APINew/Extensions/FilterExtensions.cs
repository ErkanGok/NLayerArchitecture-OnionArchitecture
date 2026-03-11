using App.APINew.Filters;
using App.Application.Contracts.Caching;
using App.Caching;

namespace APP.APINew.Extensions
{
	public static class FilterExtensions
	{
		public static IServiceCollection AddFilterExt(this IServiceCollection services)
		{
			services.AddScoped(typeof(NotFoundFilter<,>));

			return services;
		}
	}
}
