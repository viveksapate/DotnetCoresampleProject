public class UnitOfWork : IUnitOfWork
{
  private readonly AppDbContext _context;

  public IRepository<Product> Products { get; private set; }

  public UnitOfWork(AppDbContext context)
  {
    _context = context;
    Products = new Repository<Product>(_context);
  }

  public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

  public void Dispose() => _context.Dispose();
}