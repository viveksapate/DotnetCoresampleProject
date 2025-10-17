using Dapper;

public class Repository<T> : IRepository<T> where T : class
{
  private readonly IDbContext _dbContext;

  public Repository(IDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task<IEnumerable<T>> GetAllAsync()
  {
    var tableName = typeof(T).Name;
    var sql = $"SELECT * FROM {tableName}";
    using var connection = _dbContext.CreateConnection();
    return await connection.QueryAsync<T>(sql);
  }

  public async Task<T?> GetByIdAsync(int id)
  {
    var tableName = typeof(T).Name;
    var sql = $"SELECT * FROM {tableName} WHERE Id=@Id";
    using var connection = _dbContext.CreateConnection();
    return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
  }

  public async Task<int> AddAsync(T entity)
  {
    var tableName = typeof(T).Name;
    var properties = string.Join(",", entity.GetType().GetProperties().Where(p => p.Name != "Id").Select(p => p.Name));
    var values = string.Join(",", entity.GetType().GetProperties().Where(p => p.Name != "Id").Select(p => "@" + p.Name));
    var sql = $"INSERT INTO {tableName} ({properties}) VALUES ({values})";
    using var connection = _dbContext.CreateConnection();
    return await connection.ExecuteAsync(sql, entity);
  }

  public async Task<int> UpdateAsync(T entity)
  {
    var tableName = typeof(T).Name;
    var setClause = string.Join(",", entity.GetType().GetProperties().Where(p => p.Name != "Id").Select(p => $"{p.Name}=@{p.Name}"));
    var sql = $"UPDATE {tableName} SET {setClause} WHERE Id=@Id";
    using var connection = _dbContext.CreateConnection();
    return await connection.ExecuteAsync(sql, entity);
  }

  public async Task<int> DeleteAsync(int id)
  {
    var tableName = typeof(T).Name;
    var sql = $"DELETE FROM {tableName} WHERE Id=@Id";
    using var connection = _dbContext.CreateConnection();
    return await connection.ExecuteAsync(sql, new { Id = id });
  }
}