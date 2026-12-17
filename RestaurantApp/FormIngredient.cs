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
    public partial class FormIngredient : Form
    {
        private AppDbContext context;
        public FormIngredient()
        {
            InitializeComponent();
            context = new AppDbContext();
        }

        private void FormIngredient_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Saisissez le nom de l’ingrédient.");
                return;
            }

            var ingredient = new Ingredient
            {
                Name = txtName.Text
            };

            context.Ingredients.Add(ingredient);
            context.SaveChanges();

            MessageBox.Show("🎉 L’ingrédient a été ajouté avec succès !");
            txtName.Clear();
        }
    }


}
