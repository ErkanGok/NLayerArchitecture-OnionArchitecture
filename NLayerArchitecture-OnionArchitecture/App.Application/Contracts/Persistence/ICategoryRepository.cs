using APP.Domain.Categories;

namespace APP.Application.Contracts.Persistence
{
	public interface ICategoryRepository : IGenericRepository<Category,int>
	{
		Task<Category?> GetCategoryWithProductsAsync(int id);	
		Task<List<Category?>> GetCategoryWithProductsAsync();	
	}
}
