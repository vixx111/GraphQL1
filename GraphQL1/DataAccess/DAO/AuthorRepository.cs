
using System.Linq;

public class AuthorRepository
{
    private readonly AppDbContext _context;
    public AuthorRepository(AppDbContext context) => _context = context;

    public IQueryable<Author> GetAll() => _context.Authors;

    public Author GetById(int id) =>
        _context.Authors.FirstOrDefault(a => a.Id == id);
}
