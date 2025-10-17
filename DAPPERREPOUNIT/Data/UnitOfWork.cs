public class UnitOfWork : IUnitOfWork
{
  private readonly IDbContext _dbContext;

  public IRepository<Product> Products { get; private set; }

  public UnitOfWork(IDbContext dbContext)
  {
    _dbContext = dbContext;
    Products = new Repository<Product>(_dbContext);
  }

  public Task CompleteAsync()
  {
    // For Dapper, changes are executed immediately, so just return completed task
    return Task.CompletedTask;
  }

  public void Dispose()
  {
  }
}