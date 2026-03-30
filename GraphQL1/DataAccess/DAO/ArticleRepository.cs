
using System.Collections.Generic;
using System.Linq;

public class ArticleRepository
{
    private readonly AppDbContext _context;
    public ArticleRepository(AppDbContext context) => _context = context;

    public IQueryable<Article> GetAll() => _context.Articles;

    public List<Article> GetByIssue(int issueId) =>
        _context.Articles.Where(a => a.IssueId == issueId).ToList();

    public List<Article> GetByAuthor(int authorId) =>
        _context.Articles.Where(a => a.AuthorId == authorId).ToList();

    public List<Article> GetByCategory(int categoryId) =>
        _context.Articles.Where(a => a.CategoryId == categoryId).ToList();
}
