using System.Windows;
using RecipesBL;
using RecipesDAL;

namespace RecipesUI;

public partial class MainWindow : Window
{
    private readonly RecipesLogic _logic = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadRecipes();
    }

    private void LoadRecipes()
    {
        RecipesGrid.ItemsSource = _logic.GetAll();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var recipe = new Recipe
        {
            Name = "New recipe " + DateTime.Now.ToString("HH:mm:ss"),
            Instructions = "Mix",
            PrepTimeMinutes = 15,
            CategoryId = 100
        };

        _logic.AddNew(recipe);
        LoadRecipes();
    }
}