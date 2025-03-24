using receitas_da_duda.Domain.Enum;

namespace receitas_da_duda.Infrastructure.Persistense
{
    public class RecipeCook
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Ingredients { get; private set; } 
        public string Instructions { get; private set; }
        public RecipeCategory Category { get; private set; } 
        public DateTime DateCreated { get; private set; }


        public RecipeCook(string title, string description, string ingredients, string instructions, RecipeCategory category)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Ingredients = ingredients;
            Instructions = instructions;
            Category = category; 
            DateCreated = DateTime.Now;
        }

    }
}
