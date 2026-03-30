
using System;

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public int IssueId { get; set; }
    public Issue Issue { get; set; }
    public decimal Fee { get; set; }
}
