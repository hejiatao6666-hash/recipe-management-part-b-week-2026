using RecipeManagement.Core;

namespace RecipeManagement.Tests;

public sealed class RecipeManagerSavedRecipeTests
{
    [Fact]
    public void AddSavedRecipe_AcceptsExistingRecipeAndRejectsDuplicate()
    {
        IRecipeManager manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));
        Assert.False(manager.AddSavedRecipe(10));
    }

    [Fact]
    public void AddSavedRecipe_SavesDifferentRecipesIndependently()
    {
        IRecipeManager manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(20));
        Assert.False(manager.AddSavedRecipe(10));
        Assert.False(manager.AddSavedRecipe(20));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(99)]
    public void AddSavedRecipe_RejectsMissingId(int recipeId)
    {
        Assert.False(CreateManager().AddSavedRecipe(recipeId));
    }

    [Fact]
    public void AddSavedRecipe_RejectsIdInEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.False(manager.AddSavedRecipe(10));
    }

    [Fact]
    public void AddSavedRecipe_AcceptsPreviouslyMissingIdAfterCatalogueAddition()
    {
        IRecipeManager manager = CreateManager();

        Assert.False(manager.AddSavedRecipe(30));
        Assert.True(manager.AddRecipe(new Recipe { Id = 30, Title = "Fruit salad" }));
        Assert.True(manager.AddSavedRecipe(30));
        Assert.False(manager.AddSavedRecipe(30));
    }

    [Fact]
    public void AddSavedRecipe_RejectsRecipeRemovedBeforeSaving()
    {
        IRecipeManager manager = CreateManager();

        Assert.True(manager.RemoveRecipe(10));
        Assert.False(manager.AddSavedRecipe(10));
    }

    [Fact]
    public void AddSavedRecipe_KeepsSavedStateSeparateForEachManager()
    {
        IRecipeManager first = CreateManager();
        IRecipeManager second = CreateManager();

        Assert.True(first.AddSavedRecipe(10));
        Assert.True(second.AddSavedRecipe(10));
        Assert.False(first.AddSavedRecipe(10));
        Assert.False(second.AddSavedRecipe(10));
    }

    [Fact]
    public void AddSavedRecipe_PreservesExistingPartAState()
    {
        IRecipeManager manager = CreateManager();
        Assert.Equal(2, manager.AddIngredientsToShoppingList(10));
        Assert.True(manager.AddRecipeToCookingPlan(10));
        Assert.True(manager.RemoveRecipeFromCookingPlan(10));
        Assert.True(manager.AddRecipeToCookingPlan(20));
        Assert.True(manager.StartCooking(10));

        Assert.True(manager.AddSavedRecipe(10));
        Assert.False(manager.AddSavedRecipe(10));

        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal(new[] { 10, 20 }, manager.SearchByTitle("").Select(recipe => recipe.Id).OrderBy(id => id));
        Assert.Equal(2, manager.ShoppingItemCount);
        Assert.Equal(new[] { "1 carrot", "500 ml water" }, manager.GetShoppingList());
        Assert.Equal(1, manager.CookingPlanCount);
        Assert.Equal(new[] { 20 }, manager.GetCookingPlan());
        Assert.Equal(1, manager.RemovedRecipeCount);
        Assert.Equal(10, manager.PeekLastRemovedRecipe());
        Assert.Equal(2, manager.PendingInstructionCount);
        Assert.Equal("Chop carrot", manager.PeekNextInstruction());
    }

    [Theory]
    [InlineData(10)]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(99)]
    public void IsRecipeSaved_ReturnsFalseForUnsavedId(int recipeId)
    {
        Assert.False(CreateManager().IsRecipeSaved(recipeId));
    }

    [Fact]
    public void IsRecipeSaved_ChecksMembershipWithoutRemovingSavedRecipe()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(10));

        Assert.True(manager.IsRecipeSaved(10));
        Assert.True(manager.IsRecipeSaved(10));
        Assert.False(manager.IsRecipeSaved(20));
        Assert.False(manager.AddSavedRecipe(10));
    }

    [Fact]
    public void IsRecipeSaved_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.False(manager.IsRecipeSaved(10));
    }

    [Fact]
    public void IsRecipeSaved_UsesTheCurrentManagersSavedCollection()
    {
        IRecipeManager first = CreateManager();
        IRecipeManager second = CreateManager();
        Assert.True(first.AddSavedRecipe(10));

        Assert.True(first.IsRecipeSaved(10));
        Assert.False(second.IsRecipeSaved(10));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(99)]
    public void RemoveSavedRecipe_ReturnsFalseForUnsavedId(int recipeId)
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(20));

        Assert.False(manager.RemoveSavedRecipe(recipeId));
        Assert.True(manager.IsRecipeSaved(20));
    }

    [Fact]
    public void RemoveSavedRecipe_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.False(manager.RemoveSavedRecipe(10));
    }

    [Fact]
    public void RemoveSavedRecipe_RemovesOnlyRequestedIdAndAllowsSavingAgain()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(20));

        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.False(manager.IsRecipeSaved(10));
        Assert.True(manager.IsRecipeSaved(20));
        Assert.False(manager.RemoveSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.IsRecipeSaved(10));
        Assert.True(manager.RemoveSavedRecipe(20));
        Assert.False(manager.IsRecipeSaved(20));
        Assert.True(manager.IsRecipeSaved(10));
    }

    [Fact]
    public void RemoveSavedRecipe_DoesNotChangeAnotherManagersSavedCollection()
    {
        IRecipeManager first = CreateManager();
        IRecipeManager second = CreateManager();
        Assert.True(first.AddSavedRecipe(10));
        Assert.True(second.AddSavedRecipe(10));

        Assert.True(first.RemoveSavedRecipe(10));

        Assert.False(first.IsRecipeSaved(10));
        Assert.True(second.IsRecipeSaved(10));
    }

    [Fact]
    public void RemoveSavedRecipe_PreservesCatalogueAndExistingPartAState()
    {
        IRecipeManager manager = CreateManager();
        Recipe recipe = manager.FindRecipe(10)!;
        Assert.Equal(2, manager.AddIngredientsToShoppingList(10));
        Assert.True(manager.AddRecipeToCookingPlan(20));
        Assert.True(manager.RemoveRecipeFromCookingPlan(20));
        Assert.True(manager.AddRecipeToCookingPlan(10));
        Assert.True(manager.StartCooking(10));
        Assert.True(manager.AddSavedRecipe(10));

        Assert.True(manager.RemoveSavedRecipe(10));

        Assert.False(manager.IsRecipeSaved(10));
        Assert.Equal(2, manager.RecipeCount);
        Assert.Same(recipe, manager.FindRecipe(10));
        Assert.Equal(new[] { 10, 20 }, manager.SearchByTitle("").Select(item => item.Id).OrderBy(id => id));
        Assert.Equal(2, manager.ShoppingItemCount);
        Assert.Equal(new[] { "1 carrot", "500 ml water" }, manager.GetShoppingList());
        Assert.Equal(1, manager.CookingPlanCount);
        Assert.Equal(new[] { 10 }, manager.GetCookingPlan());
        Assert.Equal(1, manager.RemovedRecipeCount);
        Assert.Equal(20, manager.PeekLastRemovedRecipe());
        Assert.Equal(2, manager.PendingInstructionCount);
        Assert.Equal("Chop carrot", manager.PeekNextInstruction());
    }

    [Fact]
    public void GetSavedRecipes_ReturnsEmptyBeforeSaving()
    {
        Assert.Empty(CreateManager().GetSavedRecipes());
    }

    [Fact]
    public void GetSavedRecipes_HandlesEmptyCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());

        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void GetSavedRecipes_ReturnsEachSavedIdOnceWithoutRequiringOrder()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(20));
        Assert.True(manager.AddSavedRecipe(10));
        Assert.False(manager.AddSavedRecipe(10));
        Assert.False(manager.AddSavedRecipe(99));

        Assert.Equal(new[] { 10, 20 }, manager.GetSavedRecipes().OrderBy(id => id));
    }

    [Fact]
    public void GetSavedRecipes_ReflectsRemovalResavingAndRemovingAll()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(20));
        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.Equal(new[] { 20 }, manager.GetSavedRecipes());
        Assert.True(manager.AddSavedRecipe(10));
        Assert.Equal(new[] { 10, 20 }, manager.GetSavedRecipes().OrderBy(id => id));
        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.True(manager.RemoveSavedRecipe(20));

        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void GetSavedRecipes_ReturnedListCannotChangeSavedMembership()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(20));
        IReadOnlyList<int> saved = manager.GetSavedRecipes();
        IList<int> list = Assert.IsAssignableFrom<IList<int>>(saved);

        Assert.True(list.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => list.Add(99));
        Assert.Throws<NotSupportedException>(() => list[0] = 99);
        Assert.Throws<NotSupportedException>(() => list.Clear());

        Assert.True(manager.IsRecipeSaved(10));
        Assert.True(manager.IsRecipeSaved(20));
        Assert.False(manager.IsRecipeSaved(99));
        Assert.Equal(new[] { 10, 20 }, manager.GetSavedRecipes().OrderBy(id => id));
    }

    [Fact]
    public void GetSavedRecipes_PreviousResultRemainsUnchangedAfterSavedCollectionChanges()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(10));
        IReadOnlyList<int> previous = manager.GetSavedRecipes();
        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.True(manager.AddSavedRecipe(20));

        Assert.Equal(new[] { 10 }, previous);
        Assert.Equal(new[] { 20 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void GetSavedRecipes_ReturnsOnlyTheCurrentManagersSavedIds()
    {
        IRecipeManager first = CreateManager();
        IRecipeManager second = CreateManager();
        Assert.True(first.AddSavedRecipe(10));
        Assert.True(second.AddSavedRecipe(20));

        Assert.Equal(new[] { 10 }, first.GetSavedRecipes());
        Assert.Equal(new[] { 20 }, second.GetSavedRecipes());
    }

    private static IRecipeManager CreateManager() =>
        new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Vegetable soup",
                Ingredients = new() { "1 carrot", "500 ml water" },
                Instructions = new() { "Chop carrot", "Simmer" }
            },
            new Recipe { Id = 20, Title = "Rice bowl" }
        });
}
