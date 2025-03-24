using Microsoft.EntityFrameworkCore;
using receitas_da_duda.Infrastructure.Mappings;
using receitas_da_duda.Infrastructure.Persistense;

namespace receitas_da_duda.Infrastructure.Contexts
{
    public class RecipeCookContext(DbContextOptions<RecipeCookContext> options) : DbContext(options)
    {
        public DbSet<RecipeCook> RecipesCook { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new RecipeCookMapping());
        }
    }
}
