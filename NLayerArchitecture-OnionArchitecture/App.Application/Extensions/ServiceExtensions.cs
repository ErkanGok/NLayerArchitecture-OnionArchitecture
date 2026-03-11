using App.Application.Features.Categories;
using App.Application.Features.Products;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace App.Application.Extensions;

public static class ServiceExtensions
{
	public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
	{
		//kendi ürettiği response modeli kapatmak için kullandık(fluent validation eklenecek)
		services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);

		services.AddScoped<IProductService, ProductService>();
		services.AddScoped<ICategoryService, CategoryService>();

		//Api katmanına taşınacak
		//services.AddScoped(typeof(NotFoundFilter<,>));
		//Exceptionhandlers eklediğimiz sıra önemli
		//services.AddExceptionHandler<CriticalExceptionHandler>();
		//services.AddExceptionHandler<GlobalExceptionHandler>();

		services.AddFluentValidationAutoValidation(); // burası açık olursa asenkron validation çalışmaz, Eğer bunu kaldırırsak Product service'e geçmemiz lazım (3. yol)
		services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

		services.AddAutoMapper(Assembly.GetExecutingAssembly());

		
		
		return services;
	}
}
