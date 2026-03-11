using App.Application.Features.Categories.Create;
using App.Application.Features.Categories.Dto;
using App.Application.Features.Categories.Update;
using APP.Domain.Categories;
using AutoMapper;
using System.Globalization;

namespace App.Application.Features.Categories
{
	public class CategoryMappingProfile : Profile
	{
		public CategoryMappingProfile()
		{
			CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

			CreateMap<CategoryDto, Category>().ReverseMap();

			CreateMap<Category,CategoryWithProductsDto>().ReverseMap();

			CreateMap<CreateCategoryRequest, Category>()
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.ToLowerInvariant()));

			CreateMap<UpdateCategoryRequest, Category>()
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.ToLowerInvariant()));
		}
	}
}
