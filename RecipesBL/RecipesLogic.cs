using RecipesDAL;

namespace RecipesBL;

public class RecipesLogic
{
    private readonly RecipesService _service = new();

    public List<Recipe> GetAll()
    {
        return _service.GetAll();
    }

    public void AddNew(Recipe recipe)
    {
        _service.AddNew(recipe);
    }
}