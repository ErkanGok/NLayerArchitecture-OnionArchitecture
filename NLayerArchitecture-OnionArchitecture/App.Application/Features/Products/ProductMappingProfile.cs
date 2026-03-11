using App.Application.Features.Products.Create;
using App.Application.Features.Products.Dto;
using App.Application.Features.Products.Update;
using App.Domain.Entities;
using AutoMapper;
using System.Globalization;

namespace App.Application.Features.Products;

public class ProductMappingProfile : Profile
{
	public ProductMappingProfile()
	{
		CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

		CreateMap<Product, ProductDto>().ReverseMap();

		CreateMap<CreateProductRequest, Product>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.ToLowerInvariant()));

		CreateMap<UpdateProductRequest, Product>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.ToLowerInvariant()));
	}
}
