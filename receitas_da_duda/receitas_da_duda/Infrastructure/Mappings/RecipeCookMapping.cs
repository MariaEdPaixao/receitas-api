using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using receitas_da_duda.Infrastructure.Persistense;

namespace receitas_da_duda.Infrastructure.Mappings
{
    public class RecipeCookMapping : IEntityTypeConfiguration<RecipeCook>
    {
        public void Configure(EntityTypeBuilder<RecipeCook> builder)
        {
            builder.ToTable("RecipesCook");
            builder.HasKey("Id");
            builder.Property(recipe => recipe.Title).IsRequired().HasMaxLength(100);
            builder.Property(recipe => recipe.Description).IsRequired().HasMaxLength(500);
            builder.Property(recipe => recipe.Ingredients).IsRequired().HasMaxLength(800);
            builder.Property(recipe => recipe.Instructions).IsRequired().HasMaxLength(800);
            builder.Property(recipe => recipe.Category).IsRequired();
            builder.Property(recipe => recipe.DateCreated).IsRequired();
        }
    }
}
