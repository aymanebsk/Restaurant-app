using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace RestaurantApp
{
    public partial class FormDishes : Form
    {
        private Menu menu;
        private AppDbContext context;
        public FormDishes(Menu selectedMenu)
        {
            InitializeComponent();
            menu = selectedMenu;
        }

        private void FormDishes_Load(object sender, EventArgs e)
        {
            context = new AppDbContext();
            LoadMenus();
            LoadDishes();
            LoadRestaurants();




        }
        private void LoadRestaurants()
        {
            cbRestaurants.DataSource = context.Restaurants.ToList();
            cbRestaurants.DisplayMember = "Name";
            cbRestaurants.ValueMember = "RestaurantId";
        }


        private void LoadMenus()
        {
            cbMenus.DataSource = context.Menus.ToList();
            cbMenus.DisplayMember = "Title";
            cbMenus.ValueMember = "MenuId";
        }
        private void LoadDishes()
        {
            lvDishes.Items.Clear();

            if (cbMenus.SelectedValue == null)
                return;

            int selectedMenuId = (int)cbMenus.SelectedValue;

            var dishes = context.Dishes
                                .Where(d => d.MenuId == selectedMenuId)
                                .ToList();

            foreach (var d in dishes)
            {
                var item = new ListViewItem(d.Name);
                item.SubItems.Add(d.Price.ToString("0.00"));
                item.Tag = d;
                lvDishes.Items.Add(item);
            }
        }

        private void btnAddDish_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDishName.Text))
            {
                MessageBox.Show("Le nom du plat est requis.");
                return;
            }

            decimal price;

            if (!decimal.TryParse(
                    txtPrice.Text.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out price))
            {
                MessageBox.Show("Le prix est incorrect. Veuillez entrer un format comme : 25,50");
                return;
            }

            if (cbRestaurants.SelectedItem == null)
            {
                MessageBox.Show("Sélectionnez un restaurant.");
                return;
            }

            var restaurant = (Restaurant)cbRestaurants.SelectedItem;

            var dish = new Dish
            {
                Name = txtDishName.Text,
                Price = price,
                MenuId = (int)cbMenus.SelectedValue,
                Restaurant = restaurant.Name        
            };

            context.Dishes.Add(dish);
            context.SaveChanges();
            LoadDishes();
        }

        private void btnUpdateDish_Click(object sender, EventArgs e)
        {
            var dish = (Dish)lvDishes.SelectedItems[0].Tag;
            var restaurant = (Restaurant)cbRestaurants.SelectedItem;

            dish.Name = txtDishName.Text;
            dish.Price = decimal.Parse(txtPrice.Text);
            dish.MenuId = (int)cbMenus.SelectedValue;
            dish.Restaurant = restaurant.Name;

            context.SaveChanges();
            LoadDishes();
        }

        private void btnDeleteDish_Click(object sender, EventArgs e)
        {
            var dish = (Dish)lvDishes.SelectedItems[0].Tag;

            context.Dishes.Remove(dish);
            context.SaveChanges();
            LoadDishes();

        }

        private void lvDishes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDishes.SelectedItems.Count == 0)
                return;

            var selectedDish = (Dish)lvDishes.SelectedItems[0].Tag;

            txtDishName.Text = selectedDish.Name;
            txtPrice.Text = selectedDish.Price.ToString("0.00");

            cbMenus.SelectedValue = selectedDish.MenuId;

        }
    }
}
