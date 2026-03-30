
using System.Linq;

public class CategoryRepository
{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext context) => _context = context;

    public IQueryable<Category> GetAll() => _context.Categories;
}
