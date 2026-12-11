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

    [Fact]
    public void SearchByTitle_KeepsDifferentRecipesWithTheSameTitle()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Apple salad" },
            new Recipe { Id = 2, Title = "Apple salad" },
            new Recipe { Id = 3, Title = "Rice bowl" }
        });

        var matches = manager.SearchByTitle("APPLE");

        Assert.Equal(new[] { 1, 2 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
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
    public void SearchByIngredient_SkipsEmptyIngredientListsForNonBlankQuery()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Apple without ingredient lines" },
            new Recipe { Id = 2, Title = "Fruit salad", Ingredients = new() { "1 apple" } },
            new Recipe { Id = 3, Title = "Another empty recipe", Ingredients = new() }
        });

        Recipe match = Assert.Single(manager.SearchByIngredient("APPLE"));

        Assert.Equal(2, match.Id);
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

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void GetHighestProteinRecipes_ReturnsRequestedRecipesInDescendingOrder(int count)
    {
        IRecipeManager manager = CreateProteinManager();

        var matches = manager.GetHighestProteinRecipes(count);

        Assert.Equal(new[] { 20, 30, 10 }.Take(count), matches.Select(recipe => recipe.Id));
    }

    [Fact]
    public void GetHighestProteinRecipes_ExcludesMissingDataAndRetainsZeroProtein()
    {
        IRecipeManager manager = CreateProteinManager();

        var matches = manager.GetHighestProteinRecipes(100);

        Assert.Equal(new[] { 20, 30, 10, 60 }, matches.Select(recipe => recipe.Id));
        Assert.All(matches, recipe => Assert.NotNull(recipe.Nutrition?.ProteinG));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void GetHighestProteinRecipes_ReturnsEmptyForNonPositiveCount(int count)
    {
        Assert.Empty(CreateProteinManager().GetHighestProteinRecipes(count));
    }

    [Fact]
    public void GetHighestProteinRecipes_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    [Fact]
    public void GetHighestProteinRecipes_HandlesCatalogueWithOnlyMissingProtein()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "No nutrition" },
            new Recipe { Id = 2, Title = "No protein", Nutrition = new() { CaloriesKcal = 120 } }
        });

        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    [Fact]
    public void GetHighestProteinRecipes_AllowsTiedValuesWithoutRequiringTieOrder()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "First", Nutrition = new() { ProteinG = 20 } },
            new Recipe { Id = 2, Title = "Second", Nutrition = new() { ProteinG = 20 } },
            new Recipe { Id = 3, Title = "Third", Nutrition = new() { ProteinG = 5 } }
        });

        var matches = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 1, 2 }, matches.Select(recipe => recipe.Id).OrderBy(id => id));
    }

    [Fact]
    public void GetHighestProteinRecipes_RespectsCountWhenHighestValuesAreTied()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Lower protein", Nutrition = new() { ProteinG = 5 } },
            new Recipe { Id = 2, Title = "First highest", Nutrition = new() { ProteinG = 20 } },
            new Recipe { Id = 3, Title = "Second highest", Nutrition = new() { ProteinG = 20 } }
        });

        Recipe match = Assert.Single(manager.GetHighestProteinRecipes(1));

        Assert.Contains(match.Id, new[] { 2, 3 });
        Assert.Equal(20.0, match.Nutrition!.ProteinG);
    }

    [Fact]
    public void GetHighestProteinRecipes_ReflectsCatalogueAdditionsAndRemovals()
    {
        IRecipeManager manager = CreateProteinManager();
        var recipe = new Recipe { Id = 70, Title = "High protein", Nutrition = new() { ProteinG = 80 } };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Same(recipe, Assert.Single(manager.GetHighestProteinRecipes(1)));
        Assert.True(manager.RemoveRecipe(70));
        Assert.Equal(20, Assert.Single(manager.GetHighestProteinRecipes(1)).Id);
    }

    private static IRecipeManager CreateProteinManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe { Id = 10, Title = "Breakfast", Nutrition = new() { ProteinG = 12 } },
            new Recipe { Id = 20, Title = "Chicken", Nutrition = new() { ProteinG = 40 } },
            new Recipe { Id = 30, Title = "Beans", Nutrition = new() { ProteinG = 25 } },
            new Recipe { Id = 40, Title = "No nutrition" },
            new Recipe { Id = 50, Title = "No protein value", Nutrition = new() },
            new Recipe { Id = 60, Title = "Zero protein", Nutrition = new() { ProteinG = 0 } }
        });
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
