using Microsoft.EntityFrameworkCore;

namespace RecipesDAL;

public class RecipesService
{
    public List<Recipe> GetAll()
    {
        using var context = new RecipesContext();
        return context.Recipes.Include(r => r.Category).ToList();
    }

    public void AddNew(Recipe recipe)
    {
        using var context = new RecipesContext();
        context.Recipes.Add(recipe);
        context.SaveChanges();
    }
}