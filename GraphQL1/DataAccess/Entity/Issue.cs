
using System;
using System.Collections.Generic;

public class Issue
{
    public int Id { get; set; }
    public int Number { get; set; }
    public DateTime ReleaseDate { get; set; }
    public List<Article> Articles { get; set; }
}
