using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp
{
    public class Restaurant
    {
        public int RestaurantId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Menu> Menus { get; set; }
    }

}
