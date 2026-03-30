
using System;
using System.Linq;

public static class DataSeeder
{
    public static void SeedData(AppDbContext context)
    {
        if (context.Authors.Any()) return;

        var author = new Author { FullName = "Test Author", Email = "test@mail.com" };
        var category = new Category { Name = "IT" };
        var issue = new Issue { Number = 1, ReleaseDate = DateTime.Now };

        context.Authors.Add(author);
        context.Categories.Add(category);
        context.Issues.Add(issue);

        context.Articles.Add(new Article
        {
            Title = "Test Article",
            Author = author,
            Category = category,
            Issue = issue,
            Fee = 500
        });

        context.SaveChanges();
    }
}
