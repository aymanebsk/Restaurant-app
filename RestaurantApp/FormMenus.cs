using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class FormMenus : Form
    {
        private AppDbContext context;
        private Restaurant selectedRestaurant;
        public FormMenus(Restaurant restaurant)
        {
            InitializeComponent();
            selectedRestaurant = restaurant;
            context = new AppDbContext();

            // إعداد ListView
            lvMenus.View = View.Details;
            lvMenus.FullRowSelect = true;
            lvMenus.MultiSelect = false;
            lvMenus.HideSelection = false;

            if (lvMenus.Columns.Count == 0)
                lvMenus.Columns.Add("Titre du menu", 250);

        }

        private void FormMenus_Load(object sender, EventArgs e)
        {
            LoadMenus();

        }
        private void LoadMenus()
        {
            lvMenus.Items.Clear();
            var menus = context.Menus.Where(m => m.RestaurantId == selectedRestaurant.RestaurantId).ToList();
            foreach (var m in menus)
            {
                var item = new ListViewItem(m.Title);
                item.Tag = m;
                lvMenus.Items.Add(item);
            }
        }

        private void btnAddMenu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) return;

            var menu = new Menu
            {
                Title = txtTitle.Text,
                RestaurantId = selectedRestaurant.RestaurantId
            };
            context.Menus.Add(menu);
            context.SaveChanges();
            txtTitle.Clear();
            LoadMenus();
        }

        private void btnUpdateMenu_Click(object sender, EventArgs e)
        {
            if (lvMenus.SelectedItems.Count == 0) return;

            var menu = (Menu)lvMenus.SelectedItems[0].Tag;
            menu.Title = txtTitle.Text;
            context.SaveChanges();
            txtTitle.Clear();
            LoadMenus();
        }

        private void btnDeleteMenu_Click(object sender, EventArgs e)
        {
            if (lvMenus.SelectedItems.Count == 0) return;

            var menu = (Menu)lvMenus.SelectedItems[0].Tag;
            context.Menus.Remove(menu);
            context.SaveChanges();
            txtTitle.Clear();
            LoadMenus();
        }

        private void lvMenus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvMenus.SelectedItems.Count == 0) return;
            var menu = (Menu)lvMenus.SelectedItems[0].Tag;
            txtTitle.Text = menu.Title;
        }

        private void btnManageDishes_Click(object sender, EventArgs e)
        {
            if (lvMenus.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez un menu.");
                return;
            }

            var selectedMenu = (Menu)lvMenus.SelectedItems[0].Tag;

            FormDishes f = new FormDishes(selectedMenu);
            f.ShowDialog();

        }

        private void btnCompose_Click(object sender, EventArgs e)
        {
            new FormComposeDish().ShowDialog();

        }
    }
}
