namespace AdventOfCode.Solutions2015;

public class Day15 : Solution<long?>
{
    protected override long? FirstSolution(InputObject input)
    {
        return GeneralSolution(input);
    }

    protected override long? SecondSolution(InputObject input)
    {
        return GeneralSolution(input, true);
    }

    private static long GeneralSolution(InputObject input, bool isSecondSolution = false)
    {
        var ingredients = input.Strings.Select(line => new Ingredient(line)).ToList();
        var recipes = PopulateRecipes(ingredients, [new Recipe()]);
        return isSecondSolution
            ? recipes.Where(recipe => recipe.Calories == 500).Max(recipe => recipe.Score())
            : recipes.Max(recipe => recipe.Score());
    }

    private static List<Recipe> PopulateRecipes(List<Ingredient> ingredients, List<Recipe> recipes)
    {
        if (ingredients.Count == 1)
        {
            recipes.ForEach(recipe =>
                recipe.Ingredients.Add(ingredients.First(), 100 - recipe.Ingredients.Values.Sum()));
            return recipes;
        }

        var result = new List<Recipe>();
        foreach (var recipe in recipes)
            for (var i = 0; i <= 100 - recipe.Ingredients.Values.Sum(); i++)
                result.Add(new Recipe(
                    new Dictionary<Ingredient, int>(recipe.Ingredients) { { ingredients.First(), i } }));

        return PopulateRecipes(ingredients[1..], result);
    }

    private class Ingredient
    {
        public int Calories { get; }
        public int Capacity { get; }
        public int Durability { get; }
        public int Flavor { get; }
        public int Texture { get; }
        
        public Ingredient(string input)
        {
            var chunks = input.Split(" ").Select(chunk => chunk.Trim(',')).ToList();
            Capacity = int.Read(chunks[2]);
            Durability = int.Read(chunks[4]);
            Flavor = int.Read(chunks[6]);
            Texture = int.Read(chunks[8]);
            Calories = int.Read(chunks[10]);
        }
    }

    private class Recipe(Dictionary<Ingredient, int> ingredients)
    {
        public int Calories => Ingredients.Sum(item => item.Value * item.Key.Calories);
        public Dictionary<Ingredient, int> Ingredients { get; } = ingredients;
        
        public Recipe() : this(new Dictionary<Ingredient, int>())
        {
        }
        
        public long Score()
        {
            long total = 1;
            var score = Ingredients.Sum(item => item.Value * item.Key.Capacity);
            if (score < 1) return 0;
            total *= score;
            score = Ingredients.Sum(item => item.Value * item.Key.Durability);
            if (score < 1) return 0;
            total *= score;
            score = Ingredients.Sum(item => item.Value * item.Key.Flavor);
            if (score < 1) return 0;
            total *= score;
            score = Ingredients.Sum(item => item.Value * item.Key.Texture);
            if (score < 1) return 0;
            return total * score;
        }
    }
}