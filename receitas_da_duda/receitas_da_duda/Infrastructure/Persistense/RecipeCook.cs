using receitas_da_duda.Domain.Enum;

namespace receitas_da_duda.Infrastructure.Persistense
{
    public class Recipe
    {
        public Guid Id { get; private set; }
        public string Title { get;  set; }
        public string Description { get; set; }
        public string Ingredients { get; set; } // pode ser um campo com quebra de linha ou uma lista depois
        public string Instructions { get; set; }
        public RecipeCategory Category { get; set; } // enum
        public DateTime DateCreated { get; set; }


        public Recipe(string Title, string Description, string Ingredients, string Instructions, RecipeCategory Category)
        {
            Id = Guid.NewGuid();
            Title = Title;
            Description = Description;
            Ingredients = Ingredients;
            Instructions = Instructions;
            Category = Category; 
            DateCreated = DateTime.Now;
        }
        public void Update(string title, string description, string ingredients, string instructions, RecipeCategory category)
        {
            Title = title;
            Description = description;
            Ingredients = ingredients;
            Instructions = instructions;
            Category = category;
        }

    }
}
