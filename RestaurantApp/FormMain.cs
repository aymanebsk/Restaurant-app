using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;


namespace RestaurantApp
{
    public partial class FormMain : Form
    {
        private AppDbContext context;
        public FormMain()
        { 
            InitializeComponent();
        }


        private void FormMain_Load(object sender, EventArgs e)
        {
            context = new AppDbContext();

            listView1.Columns.Clear();
            listView1.Columns.Add("Dish ID", 80);
            listView1.Columns.Add("Dish Name", 140);
            listView1.Columns.Add("Restaurant", 140);
            listView1.Columns.Add("Price", 80);
            listView1.Columns.Add("Ingredient", 140);

            LoadDishesList();
        }
        public void ReloadDishes()
        {
            LoadDishesList();
        }


        private void LoadDishesList()
        {
            if (context != null)
            {
                context.Dispose(); 
            }

            context = new AppDbContext(); 

            listView1.Items.Clear();

            var dishes = context.Dishes
                .Include(d => d.Ingredients)
                .ToList();

            foreach (var dish in dishes)
            {
                var item = new ListViewItem(dish.DishId.ToString());
                item.SubItems.Add(dish.Name);
                item.SubItems.Add(string.IsNullOrEmpty(dish.Restaurant) ? "—" : dish.Restaurant);
                item.SubItems.Add(dish.Price.ToString("0.00"));

                string ingNames = dish.Ingredients.Any()
                    ? string.Join(", ", dish.Ingredients.Select(i => i.Name))
                    : "—";

                item.SubItems.Add(ingNames);
                listView1.Items.Add(item);
            }
        }


        private void btnRestaurants_Click(object sender, EventArgs e)
        {
            var f = new FormRestaurants();
            f.ShowDialog();   
            ReloadDishes();   
        }

    }
}
