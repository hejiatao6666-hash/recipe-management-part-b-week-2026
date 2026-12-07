using RecipeManagement.Core;

namespace RecipeManagement.Tests;

public sealed class RecipeManagerPartBTests
{
    [Theory]
    [InlineData("apple")]
    [InlineData("APPLE")]
    [InlineData("ApPlE")]
    public void SearchByTitle_MatchesCaseInsensitively(string searchText)
    {
        IRecipeManager manager = CreateManager();

        var matches = manager.SearchByTitle(searchText);

        Assert.Equal(new[] { 10, 30 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Fact]
    public void SearchByTitle_MatchesPartOfTitle()
    {
        IRecipeManager manager = CreateManager();

        Recipe match = Assert.Single(manager.SearchByTitle("rice b"));

        Assert.Same(manager.FindRecipe(20), match);
    }

    [Fact]
    public void SearchByTitle_DoesNotSearchIngredientStrings()
    {
        Assert.Empty(CreateManager().SearchByTitle("milk"));
    }

    [Fact]
    public void SearchByTitle_ReturnsEmptyForNoMatch()
    {
        Assert.Empty(CreateManager().SearchByTitle("not present"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SearchByTitle_BlankQueryReturnsAllRecipes(string? searchText)
    {
        IRecipeManager manager = CreateManager();

        var matches = manager.SearchByTitle(searchText!);

        Assert.Equal(new[] { 10, 20, 30 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Fact]
    public void SearchByTitle_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.Empty(manager.SearchByTitle("apple"));
        Assert.Empty(manager.SearchByTitle(string.Empty));
    }

    [Fact]
    public void SearchByTitle_ReflectsCatalogueAdditionsAndRemovals()
    {
        IRecipeManager manager = CreateManager();
        var recipe = new Recipe { Id = 40, Title = "Peach dessert" };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Same(recipe, Assert.Single(manager.SearchByTitle("peach")));
        Assert.True(manager.RemoveRecipe(40));
        Assert.Empty(manager.SearchByTitle("peach"));
    }

    [Theory]
    [InlineData("chicken")]
    [InlineData("CHICKEN")]
    [InlineData("ChIcKeN")]
    public void SearchByIngredient_MatchesCaseInsensitively(string searchText)
    {
        IRecipeManager manager = CreateManager();

        Recipe match = Assert.Single(manager.SearchByIngredient(searchText));

        Assert.Same(manager.FindRecipe(20), match);
    }

    [Fact]
    public void SearchByIngredient_MatchesPartOfOriginalIngredientString()
    {
        IRecipeManager manager = CreateManager();

        Recipe match = Assert.Single(manager.SearchByIngredient("G CHICK"));

        Assert.Same(manager.FindRecipe(20), match);
    }

    [Fact]
    public void SearchByIngredient_ReturnsEachRecipeOnceAndPreservesOriginalIngredients()
    {
        IRecipeManager manager = CreateManager();
        manager.FindRecipe(10)!.Ingredients.Add(" 1 tbsp APPLE juice ");

        var matches = manager.SearchByIngredient("apple");

        Assert.Equal(new[] { 10, 30 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
        Assert.Equal(10, Assert.Single(manager.SearchByIngredient("TBSP APPLE")).Id);
        Assert.Equal(new[] { "1 apple", "200 ml milk", " 1 tbsp APPLE juice " },
            manager.FindRecipe(10)!.Ingredients);
    }

    [Fact]
    public void SearchByIngredient_DoesNotSearchRecipeTitles()
    {
        Assert.Empty(CreateManager().SearchByIngredient("breakfast"));
    }

    [Fact]
    public void SearchByIngredient_ReturnsEmptyForNoMatch()
    {
        Assert.Empty(CreateManager().SearchByIngredient("not present"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SearchByIngredient_BlankQueryReturnsAllRecipes(string? searchText)
    {
        IRecipeManager manager = CreateManager();
        manager.AddRecipe(new Recipe { Id = 40, Title = "Recipe without ingredients" });

        var matches = manager.SearchByIngredient(searchText!);

        Assert.Equal(new[] { 10, 20, 30, 40 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Fact]
    public void SearchByIngredient_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.Empty(manager.SearchByIngredient("apple"));
        Assert.Empty(manager.SearchByIngredient(string.Empty));
    }

    [Fact]
    public void SearchByIngredient_ReflectsCatalogueAdditionsAndRemovals()
    {
        IRecipeManager manager = CreateManager();
        var recipe = new Recipe
        {
            Id = 40,
            Title = "Fruit dessert",
            Ingredients = new() { "2 peaches" }
        };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Same(recipe, Assert.Single(manager.SearchByIngredient("PEACH")));
        Assert.True(manager.RemoveRecipe(40));
        Assert.Empty(manager.SearchByIngredient("PEACH"));
    }

    private static IRecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Apple and Oat Breakfast",
                Ingredients = new() { "1 apple", "200 ml milk" }
            },
            new Recipe
            {
                Id = 20,
                Title = "CHICKEN Rice Bowl",
                Ingredients = new() { "200 g chicken", "1 cup rice" }
            },
            new Recipe
            {
                Id = 30,
                Title = "Apple Salad",
                Ingredients = new() { "1 apple", "2 tbsp yoghurt" }
            }
        });
    }
}
