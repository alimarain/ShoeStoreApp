using System.Collections.Generic;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    // Navigation Property: This tells EF Core that one Category has a list of many Shoes
    public List<Shoe> Shoes { get; set; } = new List<Shoe>();
}