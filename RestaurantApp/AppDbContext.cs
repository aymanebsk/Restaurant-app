using System.Collections.Generic;
using System.Data.Entity;

namespace RestaurantApp
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("RestaurantDb") { }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public IEnumerable<object> DishIngredients { get; internal set; }
    }
}
