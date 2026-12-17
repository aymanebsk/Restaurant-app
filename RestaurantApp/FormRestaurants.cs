using System;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace RestaurantApp
{
    public partial class FormRestaurants : Form
    {
        private AppDbContext context;

        public FormRestaurants()
        {
            InitializeComponent();
           
           
        }

        private void FormRestaurants_Load(object sender, EventArgs e)
        {
            try

            {
                lvRestaurants.View = View.Details;
                lvRestaurants.FullRowSelect = true;
                lvRestaurants.MultiSelect = false;
                lvRestaurants.HideSelection = false;

                if (lvRestaurants.Columns.Count == 0)
                    lvRestaurants.Columns.Add("Nom du restaurant", 250);
                context = new AppDbContext();
                LoadRestaurants();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de chargement de la base: " + ex.Message);
            }
        }

        private void LoadRestaurants()
        {
            lvRestaurants.Items.Clear();

            try
            {
                var restaurants = context.Restaurants.ToList();
                foreach (var r in restaurants)
                {
                    var item = new ListViewItem(r.Name);
                    item.Tag = r;
                    lvRestaurants.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des restaurants: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Saisissez le nom du restaurant.");
                return;
            }

            try
            {
                var restaurant = new Restaurant { Name = txtName.Text };
                context.Restaurants.Add(restaurant);
                context.SaveChanges();
                txtName.Clear();
                LoadRestaurants();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lvRestaurants.SelectedItems.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un restaurant à modifier.");
                return;
            }

            var selectedItem = lvRestaurants.SelectedItems[0];
            var restaurant = (Restaurant)selectedItem.Tag;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Saisissez un nom valide.");
                return;
            }

            try
            {
                restaurant.Name = txtName.Text;
                context.SaveChanges();
                txtName.Clear();
                LoadRestaurants();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvRestaurants.SelectedItems.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un restaurant à supprimer.");
                return;
            }

            var selectedItem = lvRestaurants.SelectedItems[0];
            var restaurant = (Restaurant)selectedItem.Tag;

            var confirm = MessageBox.Show(
                $"Voulez-vous vraiment supprimer '{restaurant.Name}' ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    context.Restaurants.Remove(restaurant);
                    context.SaveChanges();
                    txtName.Clear();
                    LoadRestaurants();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la suppression: " + ex.Message);
                }
            }
        }

        private void lvRestaurants_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvRestaurants.SelectedItems.Count == 0)
            {
                txtName.Clear();
                return;
            }

            var selectedItem = lvRestaurants.SelectedItems[0];
            var restaurant = (Restaurant)selectedItem.Tag;
            txtName.Text = restaurant.Name;
        }

        private void btnManageMenus_Click(object sender, EventArgs e)
        {
            if (lvRestaurants.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez un restaurant.");
                return;
            }

            var restaurant = (Restaurant)lvRestaurants.SelectedItems[0].Tag;
            var formMenus = new FormMenus(restaurant);
            formMenus.ShowDialog(); 
        }

    }
}
