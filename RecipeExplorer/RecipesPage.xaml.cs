namespace RecipeExplorer;

public partial class RecipesPage : ContentPage
{
    private List<Recipe> recipes;

    public RecipesPage()
    {
        InitializeComponent();

        recipes = new List<Recipe>
        {
            new Recipe
            {
                Title="French Toast",
                Category="Breakfast",
                PrepTime="15 minutes",
                Ingredients="Bread, Eggs, Milk, Sugar, Butter",
                Instructions="1) Mix eggs and milk.\n2) Dip bread.\n3) Cook until golden.",
                Description="Golden and soft French toast for a quick breakfast.",
                ImageName="frenchtoast.png"
            },
            new Recipe
            {
                Title="Classic Pancake",
                Category="Breakfast",
                PrepTime="20 minutes",
                Ingredients="Flour, Milk, Egg, Sugar, Baking powder",
                Instructions="1) Mix ingredients.\n2) Pour batter.\n3) Flip and cook.",
                Description="Fluffy pancakes served with syrup.",
                ImageName="pancake.png"
            },
            new Recipe
            {
                Title="Scrambled Eggs",
                Category="Breakfast",
                PrepTime="10 minutes",
                Ingredients="Eggs, Milk, Butter, Salt, Pepper",
                Instructions="1) Beat eggs.\n2) Cook on low heat.\n3) Stir gently until soft.",
                Description="Soft and creamy scrambled eggs.",
                ImageName="scrambledegg.png"
            },
            new Recipe
            {
                Title="Kimchi Fried Rice",
                Category="Korean",
                PrepTime="20 minutes",
                Ingredients="Rice, Kimchi, Soy sauce, Green onion, Egg",
                Instructions="1) Stir-fry kimchi.\n2) Add rice and soy sauce.\n3) Top with egg.",
                Description="Spicy and savory kimchi fried rice.",
                ImageName="kimchi.png"
            },
            new Recipe
            {
                Title="Grilled Cheese Sandwich",
                Category="Snack",
                PrepTime="10 minutes",
                Ingredients="Bread, Cheese, Butter",
                Instructions="1) Butter bread.\n2) Add cheese.\n3) Toast until melted.",
                Description="Crispy outside, melted cheese inside.",
                ImageName="grilledcheese.png"
            }
        };

        RecipeCollection.ItemsSource = recipes;
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Recipe selected)
        {
            await Navigation.PushAsync(new RecipeDetailPage(selected));
            RecipeCollection.SelectedItem = null;
        }
    }
}