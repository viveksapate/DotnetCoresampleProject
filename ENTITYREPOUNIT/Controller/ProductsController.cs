using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
  private readonly IUnitOfWork _unitOfWork;

  public ProductsController(IUnitOfWork unitOfWork)
  {
    _unitOfWork = unitOfWork;
  }

  [HttpGet]
  public async Task<IActionResult> GetAll()
  {
    var products = await _unitOfWork.Products.GetAllAsync();
    return Ok(products);
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> Get(int id)
  {
    var product = await _unitOfWork.Products.GetByIdAsync(id);
    if (product == null) return NotFound();
    return Ok(product);
  }

  [HttpPost]
  public async Task<IActionResult> Create(Product product)
  {
    await _unitOfWork.Products.AddAsync(product);
    await _unitOfWork.CompleteAsync();
    return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
  }

  [HttpPut("{id}")]
  public async Task<IActionResult> Update(int id, Product product)
  {
    var existing = await _unitOfWork.Products.GetByIdAsync(id);
    if (existing == null) return NotFound();

    existing.Name = product.Name;
    existing.Price = product.Price;

    _unitOfWork.Products.Update(existing);
    await _unitOfWork.CompleteAsync();

    return NoContent();
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(int id)
  {
    var product = await _unitOfWork.Products.GetByIdAsync(id);
    if (product == null) return NotFound();

    _unitOfWork.Products.Delete(product);
    await _unitOfWork.CompleteAsync();

    return NoContent();
  }
}