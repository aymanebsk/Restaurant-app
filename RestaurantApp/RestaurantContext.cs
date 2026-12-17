using RestaurantApp;
using System.Data.Entity;

public class RestaurantContext : DbContext
{
    public RestaurantContext() : base("RestaurantDb")
    {
    }

    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        // Many-To-Many : Dish <-> Ingredient
        modelBuilder.Entity<Dish>()
            .HasMany(d => d.Ingredients)
            .WithMany(i => i.Dishes)
            .Map(m =>
            {
                m.ToTable("DishIngredients");
                m.MapLeftKey("DishId");
                m.MapRightKey("IngredientId");
            });

        base.OnModelCreating(modelBuilder);
    }
}
