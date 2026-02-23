namespace RecipeExplorer;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        var root = new NavigationPage(new RecipesPage());
        return new Window(root);
    }
}