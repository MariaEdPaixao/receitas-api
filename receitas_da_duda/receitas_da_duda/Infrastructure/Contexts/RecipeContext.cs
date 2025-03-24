using Microsoft.EntityFrameworkCore;
using receitas_da_duda.Infrastructure.Mappings;
using receitas_da_duda.Infrastructure.Persistense;

namespace receitas_da_duda.Infrastructure.Contexts
{
    public class RecipeContext(DbContextOptions<RecipeContext> options) : DbContext(options)
    {
        public DbSet<Recipe> Recipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new RecipeMapping());
        }
    }
}
