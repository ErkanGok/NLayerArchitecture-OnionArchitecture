using App.Application.Contracts.Caching;
using App.Application.Features.Products.Create;
using App.Application.Features.Products.Dto;
using App.Application.Features.Products.Update;
using App.Domain.Entities;
using APP.Application.Contracts.Persistence;
using AutoMapper;
using System.Net;

namespace App.Application.Features.Products;

public class ProductService(IProductRepository productRepository, IUnitofWork unitofWork,IMapper mapper,ICacheService cacheService/*, IValidator<CreateProductRequest> createProductRequestValidator*/) : IProductService
{
	private const string ProductListCacheKey = "ProductListCacheKey";
	public async Task<ServiceResult<List<ProductDto>>> GetTopPriceProductAsync(int count)
	{
		var products = await productRepository.GetTopPriceProductsAsync(count);

		#region Manuel Mapping
		//var ProductsAsDto = products.Select(p => new ProductDto(p.ID, p.Name, p.Price, p.Stock)).ToList();
		#endregion

		var ProductsAsDto = mapper.Map<List<ProductDto>>(products);

		return new ServiceResult<List<ProductDto>>()
		{
			Data = ProductsAsDto
		};
	}

	public async Task<ServiceResult<List<ProductDto>>> GetAllListAsync()
	{
		var productListCached = await cacheService.GetAsync<List<ProductDto>>(ProductListCacheKey);

		if(productListCached is not null) return ServiceResult<List<ProductDto>>.Success(productListCached);

		

		var products = await productRepository.GetAllAsync();
		var productsAsDto = mapper.Map<List<ProductDto>>(products);
		await cacheService.AddAsync(ProductListCacheKey, productsAsDto, TimeSpan.FromMinutes(1));
		#region Manuel mapping
		//var productsAsDto = products.Select(p => new ProductDto(p.ID, p.Name, p.Price, p.Stock)).ToList();
		#endregion

		return ServiceResult<List<ProductDto>>.Success(productsAsDto);
	}

	public async Task<ServiceResult<List<ProductDto>>> GetPagedAllListAsync(int pageNumber, int pageSize)
	{

		var products = await productRepository.GetAllPagedAsync(pageNumber, pageSize);
		#region Manuel Mapping
		//var productsAsDto = products.Select(p => new ProductDto(p.ID, p.Name, p.Price, p.Stock)).ToList();
		#endregion
		var productsAsDto = mapper.Map<List<ProductDto>>(products);
		return ServiceResult<List<ProductDto>>.Success(productsAsDto);
	}


	public async Task<ServiceResult<ProductDto?>> GetByIdAsync(int id)
	{
		var products = await productRepository.GetByIdAsync(id);

		if (products is null)
		{
			return ServiceResult<ProductDto?>.Fail("Product Not Found", HttpStatusCode.NotFound);
		}

		var productsAsDto = mapper.Map<ProductDto>(products);
		#region Manuel Mapping
		//var productsAsDto = new ProductDto(product!.ID, product.Name, product.Price, product.Stock);
		#endregion

		return ServiceResult<ProductDto>.Success(productsAsDto)!;
	}

	public async Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest request)
	{
		//throw new CriticalException("Kritik Seviyede Bir Hata Meydana Geldi.");
		//throw new Exception("db hatası");

		// 2. way async manuel service business check
		var isProductNameExist = await productRepository.AnyAsync(x => x.Name == request.Name);

		if (isProductNameExist)
		{
			return ServiceResult<CreateProductResponse>.Fail("Ürün İsmi Veritabanında Bulunmaktadır.", HttpStatusCode.BadRequest);
		}

		#region 3. yol manuel async fluent validation validate
		//var validationResult = await createProductRequestValidator.ValidateAsync(request);

		//if (!validationResult.IsValid) 
		//{
		//	return ServiceResult<CreateProductResponse>.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList());
		//}
		#endregion

		#region ManuelMapping
		//var product = new Product()
		//{
		//	Name = request.Name,
		//	Price = request.Price,
		//	Stock = request.Stock,
		//};
		#endregion

		var product = mapper.Map<Product>(request);

		await productRepository.AddAsync(product);
		await unitofWork.SaveChangesAsync();
		return ServiceResult<CreateProductResponse>.SuccessAsCreated(new CreateProductResponse(product.Id),$"api/products/{product.Id}");
	}

	public async Task<ServiceResult> UpdateAsync(int id, UpdateProductRequest request)
	{


		var isProductNameExist = await productRepository.AnyAsync(x => x.Name == request.Name && x.Id != id);

		if (isProductNameExist)
		{
			return ServiceResult.Fail("Ürün İsmi Veritabanında Bulunmaktadır.", HttpStatusCode.BadRequest);
		}

		#region Manuel Mapping
		//product.Name = request.Name;
		//product.Price = request.Price;
		//product.Stock = request.Stock;
		#endregion

		var product = mapper.Map<Product>(request);
		product.Id = id;

		productRepository.Update(product);
		await unitofWork.SaveChangesAsync();

		return ServiceResult.Success(HttpStatusCode.NoContent);

	}

	public async Task<ServiceResult> UpdateStockAsync(UpdateProductStockRequest request)
	{
		var product = await productRepository.GetByIdAsync(request.ProductId);

		if(product is null)
		{
			return ServiceResult.Fail("Product Not Found", HttpStatusCode.NotFound);
		}

		product.Stock = request.Quantity;
		productRepository.Update(product);
		await unitofWork.SaveChangesAsync();

		return ServiceResult.Success(HttpStatusCode.NoContent);
	}

	public async Task<ServiceResult> DeleteAsync(int id)
	{
		var product = await productRepository.GetByIdAsync(id);		

		productRepository.Delete(product!);
		await unitofWork.SaveChangesAsync();
		return ServiceResult.Success(HttpStatusCode.NoContent);

	}
}
