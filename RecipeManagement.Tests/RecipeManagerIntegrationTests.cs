using RecipeManagement.Core;

namespace RecipeManagement.Tests;

public sealed class RecipeManagerIntegrationTests
{
    [Fact]
    public void CompleteWorkflow_CombinesAllPartBMethodsWithPartACollections()
    {
        var chicken = new Recipe
        {
            Id = 10,
            Title = "Chicken rice bowl",
            Ingredients = new() { "200 g chicken", "1 cup rice", "chicken stock" },
            Instructions = new() { "Prepare ingredients", "Cook rice", "Serve" },
            Nutrition = new() { ProteinG = 40 }
        };
        var beans = new Recipe
        {
            Id = 20,
            Title = "Bean rice salad",
            Ingredients = new() { "1 cup beans", "1 cup rice" },
            Nutrition = new() { ProteinG = 15 }
        };
        IRecipeManager manager = new RecipeManager(new[]
        {
            chicken,
            beans,
            new Recipe { Id = 30, Title = "No nutrition" },
            new Recipe { Id = 40, Title = "No protein", Nutrition = new() },
            new Recipe { Id = 50, Title = "Zero protein", Nutrition = new() { ProteinG = 0 } }
        });

        Assert.Equal(5, manager.RecipeCount);
        Recipe selected = Assert.Single(manager.SearchByTitle("CHICKEN"));
        Assert.Same(chicken, selected);
        Assert.Same(selected, manager.FindRecipe(selected.Id));
        Assert.Same(selected, Assert.Single(manager.SearchByIngredient("CHICKEN")));
        Assert.Equal(new[] { 10, 20, 50 }, manager.GetHighestProteinRecipes(10).Select(recipe => recipe.Id));

        Assert.True(manager.AddSavedRecipe(selected.Id));
        Assert.False(manager.AddSavedRecipe(selected.Id));
        Assert.True(manager.IsRecipeSaved(selected.Id));
        Assert.Equal(new[] { selected.Id }, manager.GetSavedRecipes());
        Assert.Equal(3, manager.AddIngredientsToShoppingList(selected.Id));
        Assert.Equal(chicken.Ingredients, manager.GetShoppingList());
        Assert.Equal(3, manager.ShoppingItemCount);
        Assert.True(manager.AddRecipeToCookingPlan(selected.Id));
        Assert.True(manager.AddRecipeToCookingPlan(beans.Id));
        Assert.False(manager.RemoveRecipe(selected.Id));

        Assert.True(manager.RemoveRecipeFromCookingPlan(selected.Id));
        Assert.Equal(new[] { beans.Id }, manager.GetCookingPlan());
        Assert.Equal(1, manager.RemovedRecipeCount);
        Assert.Equal(selected.Id, manager.PeekLastRemovedRecipe());
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { beans.Id, selected.Id }, manager.GetCookingPlan());
        Assert.Equal(2, manager.CookingPlanCount);
        Assert.Equal(0, manager.RemovedRecipeCount);
        Assert.Null(manager.PeekLastRemovedRecipe());
        Assert.True(manager.StartCooking(selected.Id));
        Assert.Equal(3, manager.PendingInstructionCount);

        Assert.True(manager.RemoveSavedRecipe(selected.Id));
        Assert.False(manager.IsRecipeSaved(selected.Id));
        Assert.Empty(manager.GetSavedRecipes());
        Assert.Same(chicken, Assert.Single(manager.SearchByTitle("CHICKEN")));
        Assert.Same(chicken, Assert.Single(manager.GetHighestProteinRecipes(1)));
        Assert.Equal(new[] { beans.Id, selected.Id }, manager.GetCookingPlan());
        Assert.Equal(chicken.Ingredients, manager.GetShoppingList());
        Assert.Equal(3, manager.PendingInstructionCount);
        foreach (string instruction in chicken.Instructions)
        {
            Assert.Equal(instruction, manager.PeekNextInstruction());
            Assert.Equal(instruction, manager.CompleteNextInstruction());
        }

        Assert.Equal(0, manager.PendingInstructionCount);
        Assert.Null(manager.PeekNextInstruction());
        Assert.Null(manager.CompleteNextInstruction());
        Assert.Equal(new[] { "Prepare ingredients", "Cook rice", "Serve" }, chicken.Instructions);
        manager.ClearShoppingList();
        Assert.Empty(manager.GetShoppingList());
        Assert.Equal(0, manager.ShoppingItemCount);
        Assert.Equal(new[] { "200 g chicken", "1 cup rice", "chicken stock" }, chicken.Ingredients);
        Assert.Equal(5, manager.RecipeCount);
    }

    [Fact]
    public void CatalogueChanges_AppearInSearchReportAndSavedWorkflow()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());
        Assert.Empty(manager.SearchByTitle("tofu"));
        Assert.Empty(manager.SearchByIngredient("tofu"));
        Assert.Empty(manager.GetHighestProteinRecipes(3));
        Assert.False(manager.AddSavedRecipe(70));
        var recipe = new Recipe
        {
            Id = 70,
            Title = "Tofu curry",
            Ingredients = new() { "200 g tofu" },
            Nutrition = new() { ProteinG = 25 }
        };

        Assert.True(manager.AddRecipe(recipe));
        Assert.Same(recipe, Assert.Single(manager.SearchByTitle("TOFU")));
        Assert.Same(recipe, Assert.Single(manager.SearchByIngredient("TOFU")));
        Assert.Same(recipe, Assert.Single(manager.GetHighestProteinRecipes(3)));
        Assert.True(manager.AddSavedRecipe(recipe.Id));
        Assert.True(manager.IsRecipeSaved(recipe.Id));
        Assert.Equal(new[] { recipe.Id }, manager.GetSavedRecipes());

        Assert.True(manager.RemoveSavedRecipe(recipe.Id));
        Assert.True(manager.RemoveRecipe(recipe.Id));
        Assert.False(manager.IsRecipeSaved(recipe.Id));
        Assert.Empty(manager.GetSavedRecipes());
        Assert.Null(manager.FindRecipe(recipe.Id));
        Assert.Empty(manager.SearchByTitle("TOFU"));
        Assert.Empty(manager.SearchByIngredient("TOFU"));
        Assert.Empty(manager.GetHighestProteinRecipes(3));
        Assert.False(manager.AddSavedRecipe(recipe.Id));
        Assert.Equal(0, manager.RecipeCount);
    }

    [Fact]
    public void LoadedCatalogue_UsesSuppliedModelsAndLoaderThroughoutWorkflow()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "integration-recipes.json");
        IReadOnlyList<Recipe> recipes = RecipeLoader.Load(path);
        IRecipeManager manager = new RecipeManager(recipes);

        Assert.Equal(3, recipes.Count);
        Assert.Equal(3, manager.RecipeCount);
        Recipe selected = Assert.Single(manager.SearchByTitle("LENTIL"));
        Assert.Same(recipes[0], selected);
        Assert.Same(selected, Assert.Single(manager.SearchByIngredient("LENTIL")));
        Assert.NotNull(selected.Nutrition);
        Assert.Equal(18.5, selected.Nutrition.ProteinG);
        Assert.Null(manager.FindRecipe(8)!.Nutrition);
        Assert.NotNull(manager.FindRecipe(9)!.Nutrition);
        Assert.Null(manager.FindRecipe(9)!.Nutrition!.ProteinG);
        Assert.Same(selected, Assert.Single(manager.GetHighestProteinRecipes(3)));

        Assert.True(manager.AddSavedRecipe(selected.Id));
        Assert.True(manager.IsRecipeSaved(selected.Id));
        Assert.Equal(new[] { selected.Id }, manager.GetSavedRecipes());
        Assert.Equal(2, manager.AddIngredientsToShoppingList(selected.Id));
        Assert.Equal(new[] { "1 cup lentils", "lentil stock" }, manager.GetShoppingList());
        Assert.True(manager.StartCooking(selected.Id));
        Assert.Equal("Rinse lentils", manager.CompleteNextInstruction());
        Assert.Equal("Simmer", manager.CompleteNextInstruction());
        Assert.Null(manager.CompleteNextInstruction());
        Assert.True(manager.RemoveSavedRecipe(selected.Id));
        Assert.False(manager.IsRecipeSaved(selected.Id));
        Assert.Empty(manager.GetSavedRecipes());
    }
}
