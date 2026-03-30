
using System.Collections.Generic;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public List<Article> Articles { get; set; }
}
