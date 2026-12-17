using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Dish> Dishes { get; set; }
    }
    public class DishIngredient
    {
        public int DishId { get; set; }
        public Dish Dish { get; set; }

        public int IngredientId { get; set; }
        public Ingredient Ingredient { get; set; }
    }


}
