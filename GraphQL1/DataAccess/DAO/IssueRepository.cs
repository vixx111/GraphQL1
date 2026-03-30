
using System.Linq;

public class IssueRepository
{
    private readonly AppDbContext _context;
    public IssueRepository(AppDbContext context) => _context = context;

    public IQueryable<Issue> GetAll() => _context.Issues;
}
