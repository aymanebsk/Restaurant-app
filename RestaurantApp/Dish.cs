using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp
{
    public class Dish
    {
        public int DishId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }


        public int MenuId { get; set; }
        public virtual Menu Menu { get; set; }

        public virtual ICollection<Ingredient> Ingredients { get; set; }
        public string Restaurant { get; internal set; }
    }

}
