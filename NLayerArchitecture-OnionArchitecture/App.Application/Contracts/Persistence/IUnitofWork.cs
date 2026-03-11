namespace APP.Application.Contracts.Persistence;

public interface IUnitofWork
{
	Task<int> SaveChangesAsync();
}
