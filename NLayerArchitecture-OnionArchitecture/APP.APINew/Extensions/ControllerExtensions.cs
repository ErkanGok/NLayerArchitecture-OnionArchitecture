using App.APINew.Filters;

namespace APP.APINew.Extensions;

public static class ControllerExtensions
{
	public static IServiceCollection AddControllersWithFiltersExt(this IServiceCollection services)
	{
		services.AddControllers(options =>
		{
			options.Filters.Add<FluentValidationFilter>();
			options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true; //=> reference type'ler için null kontrolü gerçekleştirmicek
		});

		return services;
	}
}
