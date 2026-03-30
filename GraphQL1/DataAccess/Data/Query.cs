
using System;
using System.Collections.Generic;
using System.Linq;

public class Query
{
    public IQueryable<Author> GetAuthors([Service] AuthorRepository repo) => repo.GetAll();

    public List<Article> GetArticlesByIssue(int issueId, [Service] ArticleRepository repo) =>
        repo.GetByIssue(issueId);

    public decimal GetTotalFeeByIssue(int issueId, [Service] ArticleRepository repo) =>
        repo.GetByIssue(issueId).Sum(a => a.Fee);

    public Author GetAuthor(int id, [Service] AuthorRepository repo) =>
        repo.GetById(id);

    public decimal GetTotalFeeByAuthor(int authorId, [Service] ArticleRepository repo) =>
        repo.GetByAuthor(authorId).Sum(a => a.Fee);
}
