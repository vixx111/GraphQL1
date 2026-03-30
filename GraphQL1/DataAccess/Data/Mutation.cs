
public class Mutation
{
    public Author AddAuthor(string name, string email, [Service] AppDbContext context)
    {
        var author = new Author { FullName = name, Email = email };
        context.Authors.Add(author);
        context.SaveChanges();
        return author;
    }
}
