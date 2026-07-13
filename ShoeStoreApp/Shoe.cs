public class Shoe
{
    public int Id { get; set; }
    public string ModelName { get; set; }
    public int Price { get; set; }

    // Foreign Key Property: Connects this shoe to a specific Category ID row
    public int CategoryId { get; set; }

    // Navigation Property: Allows our C# code to see the Category object directly
    public Category Category { get; set; }
}