using App.Domain.Entities;
using App.Domain.Entities.Common;

namespace APP.Domain.Categories;

public class Category : BaseEntity<int>, IAuditEntity
{
	
	public string Name { get; set; } = default!;
	public List<Product>? Products { get; set; }
	public DateTime Created { get; set; }
	public DateTime? Updated { get; set; }
}
