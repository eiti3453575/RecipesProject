using RecipesProject;
using Microsoft.EntityFrameworkCore;

using var db = new RecipesContext();
    
        if (!db.Categories.Any())
            {
                var dairy = new Category { Name = "חלבי" };
                var meat = new Category { Name = "בשרי" };
                var parve = new Category { Name = "פרווה" };

                var pancakes = new Recipe { Name = "פנקייק", Instructions = "לערבב ולטגן", PrepTimeMinutes = 20, Category = dairy };
                var soup = new Recipe { Name = "מרק עוף", Instructions = "לבשל על אש נמוכה", PrepTimeMinutes = 90, Category = meat };
                var salad = new Recipe { Name = "סלט ירקות", Instructions = "לחתוך ולתבל", PrepTimeMinutes = 10, Category = parve };

                var milk = new Ingredient { Name = "חלב", Amount = "כוס", Recipe = pancakes };
                var chicken = new Ingredient { Name = "עוף", Amount = "חצי קילו", Recipe = soup };
                var tomato = new Ingredient { Name = "עגבניה", Amount = "3 יחידות", Recipe = salad };

                db.Categories.AddRange(dairy, meat, parve);
                db.Recipes.AddRange(pancakes, soup, salad);
                db.Ingredients.AddRange(milk, chicken, tomato);

                db.SaveChanges();
                Console.WriteLine("The data was added!");
            }
            else
            {
                Console.WriteLine("The data already exists.");
            }
AddCategory();

void AddCategory()
{
    Console.WriteLine("Enter category name:");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty.");
        return;
    }

    using var context = new RecipesContext();
    var category = new Category { Name = name };

    context.Categories.Add(category);
    context.SaveChanges();

    Console.WriteLine($"Category added with ID {category.Id}");
}
Console.WriteLine("Enter category ID to delete:");

if (int.TryParse(Console.ReadLine(), out int id))
{
    DeleteById(id);
}
else
{
    Console.WriteLine("Invalid number.");
}

void DeleteById(int categoryId)
{
    using var context = new RecipesContext();
    var category = context.Categories.Find(categoryId);

    if (category == null)
    {
        Console.WriteLine("Category not found.");
        return;
    }

    DeleteCategory(category);
}

void DeleteCategory(Category category)
{
    using var context = new RecipesContext();
    context.Categories.Remove(category);
    context.SaveChanges();
    Console.WriteLine($"Category {category.Name} deleted.");
}

ShowQuickRecipes(30);

void ShowQuickRecipes(int maxMinutes)
{
    using var context = new RecipesContext();

    var recipes = context.Recipes
        .Include(r => r.Category)
        .Include(r => r.Ingredients)
        .Where(r => r.PrepTimeMinutes <= maxMinutes)
        .ToList();

    foreach (var r in recipes)
    {
        Console.WriteLine($"{r.Name} ({r.PrepTimeMinutes} min) - {r.Category?.Name}");

        foreach (var i in r.Ingredients)
        {
            Console.WriteLine($"   {i.Name}: {i.Amount}");
        }
    }
}
