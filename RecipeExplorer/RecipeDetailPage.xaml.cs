namespace RecipeExplorer;

public partial class RecipeDetailPage : ContentPage
{
    public RecipeDetailPage(Recipe item)
    {
        InitializeComponent();

        RecipeImage.Source = item.ImageName;
        LblTitle.Text = item.Title;
        LblCategory.Text = item.Category;
        LblPrepTime.Text = item.PrepTime;
        LblIngredients.Text = item.Ingredients;
        LblInstructions.Text = item.Instructions;
        LblDescription.Text = item.Description;
    }
}