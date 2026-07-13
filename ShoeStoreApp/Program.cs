using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

using (var context = new AppDbContext())
{
    Console.WriteLine("=== STEP 1: ADD CATEGORIES & CONNECTED DATA ===");

    // Create a category object
    Category lifestyle = new Category { Name = "Lifestyle Sneakers" };

    // Create shoes and assign them directly to that category object
    Shoe s1 = new Shoe { ModelName = "Air Force 1", Price = 115, Category = lifestyle };
    Shoe s2 = new Shoe { ModelName = "New Balance 550", Price = 120, Category = lifestyle };

    // Adding the category automatically adds the connected shoes!
    context.Categories.Add(lifestyle);
    context.SaveChanges();
    Console.WriteLine("Category and relational shoes saved seamlessly!\n");

    Console.WriteLine("=== STEP 2: LOGIC QUERYING WITH JOIN DATA ===");

    // Enterprise rule: By default, EF Core won't load connected data automatically to save speed.
    // We use the '.Include()' command to tell it to explicitly load the Category text data!
    var shoeList = context.Shoes.Include(s => s.Category).ToList();

    foreach (var shoe in shoeList)
    {
        // Now we can access properties across tables using a single dot dot notation!
        Console.WriteLine($"Shoe: {shoe.ModelName} | Category: {shoe.Category.Name} | Price: ${shoe.Price}");
    }
}